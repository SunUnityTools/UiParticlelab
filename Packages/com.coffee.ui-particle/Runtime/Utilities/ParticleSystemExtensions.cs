using System;
using System.Collections.Generic;
using UnityEngine;

namespace Coffee.UIParticleInternal
{
    internal static class ParticleSystemExtensions
    {
        private static ParticleSystem.Particle[] s_TmpParticles = new ParticleSystem.Particle[2048];

        public static ParticleSystem.Particle[] GetParticleArray(int size)
        {
            if (s_TmpParticles.Length < size)
            {
                size = Mathf.NextPowerOfTwo(size);
                s_TmpParticles = new ParticleSystem.Particle[size];
            }

            return s_TmpParticles;
        }

        public static void ValidateShape(this ParticleSystem self)
        {
            var shape = self.shape;
            if (shape.enabled && shape.alignToDirection)
            {
                if (Mathf.Approximately(shape.scale.x * shape.scale.y * shape.scale.z, 0))
                {
                    if (Mathf.Approximately(shape.scale.x, 0))
                    {
                        shape.scale.Set(0.0001f, shape.scale.y, shape.scale.z);
                    }
                    else if (Mathf.Approximately(shape.scale.y, 0))
                    {
                        shape.scale.Set(shape.scale.x, 0.0001f, shape.scale.z);
                    }
                    else if (Mathf.Approximately(shape.scale.z, 0))
                    {
                        shape.scale.Set(shape.scale.x, shape.scale.y, 0.0001f);
                    }
                }
            }
        }

        public static bool CanBakeMesh(this ParticleSystemRenderer self)
        {
            // #69: Editor crashes when mesh is set to null when `ParticleSystem.RenderMode = Mesh`
            if (self.renderMode == ParticleSystemRenderMode.Mesh && self.mesh == null) return false;

            // #61: When `ParticleSystem.RenderMode = None`, an error occurs
            if (self.renderMode == ParticleSystemRenderMode.None) return false;

            return true;
        }

        public static ParticleSystemSimulationSpace GetActualSimulationSpace(this ParticleSystem self)
        {
            var main = self.main;
            var space = main.simulationSpace;
            if (space == ParticleSystemSimulationSpace.Custom && !main.customSimulationSpace)
            {
                space = ParticleSystemSimulationSpace.Local;
            }

            return space;
        }

        public static bool IsLocalSpace(this ParticleSystem self)
        {
            return GetActualSimulationSpace(self) == ParticleSystemSimulationSpace.Local;
        }

        public static bool IsWorldSpace(this ParticleSystem self)
        {
            return GetActualSimulationSpace(self) == ParticleSystemSimulationSpace.World;
        }

        // Canvas draws in sibling order. Material queues must not override the authored layers.
        public static int CompareForRendering(this ParticleSystemRenderer a, ParticleSystemRenderer b, Transform root)
        {
            if (!a) return b ? 1 : 0;
            if (!b) return -1;

            var layerA = a.sortingLayerID;
            var layerB = b.sortingLayerID;
            if (layerA != layerB)
            {
                var layer = SortingLayer.GetLayerValueFromID(layerA).CompareTo(SortingLayer.GetLayerValueFromID(layerB));
                if (layer != 0) return layer;
            }

            var order = a.sortingOrder.CompareTo(b.sortingOrder);
            if (order != 0) return order;

            var zA = root.InverseTransformPoint(a.transform.position).z + a.sortingFudge;
            var zB = root.InverseTransformPoint(b.transform.position).z + b.sortingFudge;
            return Mathf.Approximately(zA, zB) ? 0 : zB.CompareTo(zA);
        }

        public static Texture2D GetTextureForSprite(this ParticleSystem self)
        {
            if (self == null) return null;

            // Get sprite's texture.
            var tsaModule = self.textureSheetAnimation;
            if (!tsaModule.enabled || tsaModule.mode != ParticleSystemAnimationMode.Sprites) return null;

            for (var i = 0; i < tsaModule.spriteCount; i++)
            {
                var sprite = tsaModule.GetSprite(i);
                if (sprite == null) continue;

                return sprite.GetActualTexture();
            }

            return null;
        }

        public static void Exec(this List<ParticleSystem> self, Action<ParticleSystem> action)
        {
            foreach (var p in self)
            {
                if (p == null) continue;
                action.Invoke(p);
            }
        }

        public static ParticleSystem GetMainEmitter(this ParticleSystem self, List<ParticleSystem> list)
        {
            if (self == null || list == null || list.Count == 0) return null;

            for (var i = 0; i < list.Count; i++)
            {
                var parent = list[i];
                if (parent != self && IsSubEmitterOf(self, parent)) return parent;
            }

            return null;
        }

        public static bool IsSubEmitterOf(this ParticleSystem self, ParticleSystem parent)
        {
            if (self == null || parent == null) return false;

            var subEmitters = parent.subEmitters;
            if (!subEmitters.enabled) return false; // No sub emitters.

            var count = subEmitters.subEmittersCount;
            for (var i = 0; i < count; i++)
            {
                if (subEmitters.GetSubEmitterSystem(i) == self) return true;
            }

            return false;
        }
    }
}
