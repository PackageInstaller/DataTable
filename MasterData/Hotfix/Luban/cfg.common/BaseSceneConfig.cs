using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class BaseSceneConfig : BeanBase
{
	public readonly int Id;

	public readonly string SceneName;

	public readonly string SceneHLODName;

	public readonly int IsOpenClientNavmesh;

	public readonly List<int> NavMeshs;

	public readonly bool HasPCScene;

	public readonly bool PreBuildEnabled;

	public readonly string ScenePath;

	public readonly string Icon;

	public readonly string Icon2;

	public readonly string SceneMap;

	public readonly int? Name;

	public readonly int Range;

	public readonly int RoomShow;

	public readonly float CenterX;

	public readonly float CenterY;

	public readonly float CenterZ;

	public readonly float MapSizeX;

	public readonly float MapSizeY;

	public readonly float MapRotation;

	public readonly float MiniMapFOV;

	public readonly string SceneMapPath;

	public readonly float SceneNearClipPlane;

	public readonly float SceneFarClipPlane;

	public const int __ID__ = 1061575994;

	public BaseSceneConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		SceneName = _buf.ReadString();
		SceneHLODName = _buf.ReadString();
		IsOpenClientNavmesh = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		NavMeshs = new List<int>(num);
		for (int i = 0; i < num; i++)
		{
			int item = _buf.ReadInt();
			NavMeshs.Add(item);
		}
		HasPCScene = _buf.ReadBool();
		PreBuildEnabled = _buf.ReadBool();
		ScenePath = _buf.ReadString();
		Icon = _buf.ReadString();
		Icon2 = _buf.ReadString();
		SceneMap = _buf.ReadString();
		if (_buf.ReadBool())
		{
			Name = _buf.ReadInt();
		}
		else
		{
			Name = null;
		}
		Range = _buf.ReadInt();
		RoomShow = _buf.ReadInt();
		CenterX = _buf.ReadFloat();
		CenterY = _buf.ReadFloat();
		CenterZ = _buf.ReadFloat();
		MapSizeX = _buf.ReadFloat();
		MapSizeY = _buf.ReadFloat();
		MapRotation = _buf.ReadFloat();
		MiniMapFOV = _buf.ReadFloat();
		SceneMapPath = _buf.ReadString();
		SceneNearClipPlane = _buf.ReadFloat();
		SceneFarClipPlane = _buf.ReadFloat();
	}

	public static BaseSceneConfig DeserializeBaseSceneConfig(ByteBuf _buf)
	{
		return new BaseSceneConfig(_buf);
	}

	public override int GetTypeId()
	{
		return 1061575994;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",sceneName:" + SceneName + ",sceneHLODName:" + SceneHLODName + ",isOpenClientNavmesh:" + IsOpenClientNavmesh + ",NavMeshs:" + StringUtil.CollectionToString(NavMeshs) + ",hasPCScene:" + HasPCScene + ",PreBuildEnabled:" + PreBuildEnabled + ",scenePath:" + ScenePath + ",icon:" + Icon + ",icon2:" + Icon2 + ",sceneMap:" + SceneMap + ",name:" + Name + ",range:" + Range + ",roomShow:" + RoomShow + ",centerX:" + CenterX + ",centerY:" + CenterY + ",centerZ:" + CenterZ + ",mapSizeX:" + MapSizeX + ",mapSizeY:" + MapSizeY + ",mapRotation:" + MapRotation + ",miniMapFOV:" + MiniMapFOV + ",sceneMapPath:" + SceneMapPath + ",SceneNearClipPlane:" + SceneNearClipPlane + ",SceneFarClipPlane:" + SceneFarClipPlane + ",}";
	}
}
