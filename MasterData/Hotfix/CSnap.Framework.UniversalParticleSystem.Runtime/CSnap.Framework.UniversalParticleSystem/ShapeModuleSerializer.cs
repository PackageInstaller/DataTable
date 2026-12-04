using UnityEngine;

namespace CSnap.Framework.UniversalParticleSystem;

public static class ShapeModuleSerializer
{
	public static void Read(this ref ParticleSystem.ShapeModule shape, NativeByteReader reader, int index, UniversalParticleSystemProxy proxy)
	{
		ParticleSystemShapeType value = ParticleSystemShapeType.Sphere;
		reader.Serialize(ref value);
		shape.shapeType = value;
		if (value == ParticleSystemShapeType.Cone)
		{
			float value2 = 0f;
			reader.Serialize(ref value2);
			shape.angle = value2;
		}
		if (value == ParticleSystemShapeType.Sphere || value == ParticleSystemShapeType.Hemisphere || value == ParticleSystemShapeType.Cone || value == ParticleSystemShapeType.Donut || value == ParticleSystemShapeType.Circle || value == ParticleSystemShapeType.SingleSidedEdge)
		{
			float value3 = 0f;
			reader.Serialize(ref value3);
			shape.radius = value3;
		}
		if (value == ParticleSystemShapeType.Donut)
		{
			float value4 = 0f;
			reader.Serialize(ref value4);
			shape.donutRadius = value4;
		}
		if (value == ParticleSystemShapeType.Sphere || value == ParticleSystemShapeType.Hemisphere || value == ParticleSystemShapeType.Cone || value == ParticleSystemShapeType.Donut || value == ParticleSystemShapeType.Circle)
		{
			float value5 = 0f;
			reader.Serialize(ref value5);
			shape.radiusThickness = value5;
			float value6 = 0f;
			reader.Serialize(ref value6);
			shape.arc = value6;
			ParticleSystemShapeMultiModeValue value7 = ParticleSystemShapeMultiModeValue.Random;
			reader.Serialize(ref value7);
			shape.arcMode = value7;
			if (value7 == ParticleSystemShapeMultiModeValue.Random || value7 == ParticleSystemShapeMultiModeValue.BurstSpread)
			{
				float value8 = 0f;
				reader.Serialize(ref value8);
				shape.arcSpread = value8;
			}
			if (value7 == ParticleSystemShapeMultiModeValue.PingPong || value7 == ParticleSystemShapeMultiModeValue.Loop)
			{
				ParticleSystem.MinMaxCurve minMaxCurve = default;
				minMaxCurve.Read(reader);
				shape.arcSpeed = minMaxCurve;
			}
		}
		if (value == ParticleSystemShapeType.Cone || value == ParticleSystemShapeType.ConeVolume)
		{
			float value9 = 0f;
			reader.Serialize(ref value9);
			shape.length = value9;
		}
		if (value == ParticleSystemShapeType.BoxShell || value == ParticleSystemShapeType.BoxEdge)
		{
			Vector3 value10 = Vector3.zero;
			reader.Serialize(ref value10);
			shape.boxThickness = value10;
		}
		if (value == ParticleSystemShapeType.Mesh || value == ParticleSystemShapeType.MeshRenderer || value == ParticleSystemShapeType.SkinnedMeshRenderer || value == ParticleSystemShapeType.Sprite || value == ParticleSystemShapeType.SpriteRenderer)
		{
			byte value11 = 0;
			reader.Serialize(ref value11);
			shape.meshShapeType = (ParticleSystemMeshShapeType)value11;
			if (value == ParticleSystemShapeType.Mesh || value == ParticleSystemShapeType.MeshRenderer || value == ParticleSystemShapeType.SkinnedMeshRenderer)
			{
				if (shape.meshShapeType == ParticleSystemMeshShapeType.Vertex || shape.meshShapeType == ParticleSystemMeshShapeType.Edge)
				{
					byte value12 = 0;
					reader.Serialize(ref value12);
					shape.meshSpawnMode = (ParticleSystemShapeMultiModeValue)value12;
					if (shape.meshShapeType == ParticleSystemMeshShapeType.Edge)
					{
						float value13 = 0f;
						reader.Serialize(ref value13);
						shape.meshSpawnSpread = value13;
					}
				}
				shape.mesh = proxy.contexts[index].shapeMesh;
				bool value14 = false;
				reader.Serialize(ref value14);
				shape.useMeshMaterialIndex = value14;
				if (value14)
				{
					int value15 = 0;
					reader.Serialize(ref value15);
					shape.meshMaterialIndex = value15;
				}
				bool value16 = false;
				reader.Serialize(ref value16);
				shape.useMeshColors = value16;
			}
			else
			{
				shape.sprite = proxy.contexts[index].shapeSprite;
			}
			float value17 = 0f;
			reader.Serialize(ref value17);
			shape.normalOffset = value17;
		}
		shape.texture = proxy.contexts[index].shapeTexture;
		Vector3 value18 = Vector3.zero;
		reader.Serialize(ref value18);
		shape.position = value18;
		Vector3 value19 = Vector3.zero;
		reader.Serialize(ref value19);
		shape.rotation = value19;
		Vector3 value20 = Vector3.zero;
		reader.Serialize(ref value20);
		shape.scale = value20;
		bool value21 = false;
		reader.Serialize(ref value21);
		shape.alignToDirection = value21;
		float value22 = 0f;
		reader.Serialize(ref value22);
		shape.randomDirectionAmount = value22;
		float value23 = 0f;
		reader.Serialize(ref value23);
		shape.sphericalDirectionAmount = value23;
		float value24 = 0f;
		reader.Serialize(ref value24);
		shape.randomPositionAmount = value24;
	}
}
