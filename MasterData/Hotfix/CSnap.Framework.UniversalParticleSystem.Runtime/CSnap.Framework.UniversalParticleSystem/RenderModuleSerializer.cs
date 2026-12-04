using System.Collections.Generic;
using CSnap.Util;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.Rendering;

namespace CSnap.Framework.UniversalParticleSystem;

public static class RenderModuleSerializer
{
	public static void Read(this ParticleSystemRenderer renderer, NativeByteReader reader, int index, UniversalParticleSystemProxy proxy)
	{
		byte value = 0;
		reader.Serialize(ref value);
		renderer.renderMode = (ParticleSystemRenderMode)value;
		if (renderer.renderMode == ParticleSystemRenderMode.None)
		{
			return;
		}
		if (renderer.renderMode == ParticleSystemRenderMode.Stretch)
		{
			float value2 = 0f;
			reader.Serialize(ref value2);
			renderer.cameraVelocityScale = value2;
			float value3 = 0f;
			reader.Serialize(ref value3);
			renderer.velocityScale = value3;
			float value4 = 0f;
			reader.Serialize(ref value4);
			renderer.lengthScale = value4;
			bool value5 = false;
			reader.Serialize(ref value5);
			renderer.freeformStretching = value5;
			bool value6 = false;
			reader.Serialize(ref value6);
			renderer.rotateWithStretchDirection = value6;
		}
		if (renderer.renderMode == ParticleSystemRenderMode.Mesh)
		{
			byte value7 = 0;
			reader.Serialize(ref value7);
			renderer.meshDistribution = (ParticleSystemMeshDistribution)value7;
			int value8 = 0;
			reader.Serialize(ref value8);
			renderer.SetMeshes(proxy.contexts[index].meshes);
			if (renderer.meshDistribution == ParticleSystemMeshDistribution.NonUniformRandom)
			{
				float[] array = SizedArrayPool<float>.Shared.Rent(value8);
				for (int i = 0; i < value8; i++)
				{
					reader.Serialize(ref array[i]);
				}
				renderer.SetMeshWeightings(array);
			}
		}
		else
		{
			float value9 = 0f;
			reader.Serialize(ref value9);
			renderer.normalDirection = value9;
		}
		renderer.sharedMaterial = proxy.contexts[index].material;
		byte value10 = 0;
		reader.Serialize(ref value10);
		renderer.sortMode = (ParticleSystemSortMode)value10;
		float value11 = 0f;
		reader.Serialize(ref value11);
		renderer.sortingFudge = value11;
		if (renderer.renderMode != ParticleSystemRenderMode.Mesh)
		{
			float value12 = 0f;
			float value13 = 0f;
			reader.Serialize(ref value12);
			reader.Serialize(ref value13);
			renderer.minParticleSize = value12;
			renderer.maxParticleSize = value13;
		}
		if (renderer.renderMode == ParticleSystemRenderMode.Billboard || renderer.renderMode == ParticleSystemRenderMode.Mesh)
		{
			byte value14 = 0;
			reader.Serialize(ref value14);
			renderer.alignment = (ParticleSystemRenderSpace)value14;
		}
		float value15 = 0f;
		float value16 = 0f;
		float value17 = 0f;
		reader.Serialize(ref value15);
		reader.Serialize(ref value16);
		reader.Serialize(ref value17);
		renderer.flip = new Vector3(value15, value16, value17);
		if (renderer.renderMode == ParticleSystemRenderMode.Billboard)
		{
			bool value18 = false;
			reader.Serialize(ref value18);
			renderer.allowRoll = value18;
		}
		else if (renderer.renderMode == ParticleSystemRenderMode.Mesh)
		{
			bool value19 = false;
			reader.Serialize(ref value19);
			renderer.enableGPUInstancing = value19;
		}
		float value20 = 0f;
		float value21 = 0f;
		float value22 = 0f;
		reader.Serialize(ref value20);
		reader.Serialize(ref value21);
		reader.Serialize(ref value22);
		renderer.pivot = new Vector3(value20, value21, value22);
		byte value23 = 0;
		reader.Serialize(ref value23);
		renderer.maskInteraction = (SpriteMaskInteraction)value23;
		bool value24 = false;
		reader.Serialize(ref value24);
		List<ParticleSystemVertexStream> list = CollectionPool<List<ParticleSystemVertexStream>, ParticleSystemVertexStream>.Get();
		if (value24)
		{
			int value25 = 0;
			reader.Serialize(ref value25);
			for (int j = 0; j < value25; j++)
			{
				ParticleSystemVertexStream value26 = ParticleSystemVertexStream.Position;
				reader.Serialize(ref value26);
				list.Add(value26);
			}
		}
		else
		{
			list.Add(ParticleSystemVertexStream.Position);
			list.Add(ParticleSystemVertexStream.Normal);
			list.Add(ParticleSystemVertexStream.Color);
			list.Add(ParticleSystemVertexStream.UV);
		}
		renderer.SetActiveVertexStreams(list);
		CollectionPool<List<ParticleSystemVertexStream>, ParticleSystemVertexStream>.Release(list);
		byte value27 = 0;
		reader.Serialize(ref value27);
		renderer.shadowCastingMode = (ShadowCastingMode)value27;
		bool value28 = false;
		reader.Serialize(ref value28);
		renderer.receiveShadows = value28;
		float value29 = 0f;
		reader.Serialize(ref value29);
		renderer.shadowBias = value29;
		byte value30 = 0;
		reader.Serialize(ref value30);
		renderer.motionVectorGenerationMode = (MotionVectorGenerationMode)value30;
		int value31 = 0;
		reader.Serialize(ref value31);
		renderer.sortingLayerID = value31;
		int value32 = 0;
		reader.Serialize(ref value32);
		renderer.sortingOrder = value32;
	}
}
