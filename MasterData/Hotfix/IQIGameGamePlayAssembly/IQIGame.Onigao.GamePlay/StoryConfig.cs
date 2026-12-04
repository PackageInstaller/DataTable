using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class StoryConfig : SerializeCustomConfig
{
	public EStoryMode storyType;

	public List<StoryNodeConfig> nodes = new List<StoryNodeConfig>();

	public bool hasService;

	public bool has3D;

	public string synopsis;

	public float cameraMoveTime;

	public Vector3 endMainPos;

	public float endMainRot;

	public bool dontSwitchPhasing;

	private Dictionary<int, int> id2Index = new Dictionary<int, int>();

	public StoryNodeConfig GetNode(int id)
	{
		return nodes.get_Item(GetIndex(id));
	}

	public int GetIndex(int id)
	{
		return id2Index.get_Item(id);
	}

	public static StoryConfig Parse(string json)
	{
		return JsonHelper.DeserializeJson<StoryConfig>(json);
	}

	public static string ToJson(StoryConfig config)
	{
		config.SetPropertyBeforeSerialize();
		return JsonHelper.SerializeObject(config);
	}

	public override void Serialize(ByteBuf _buf)
	{
		SetPropertyBeforeSerialize();
		_buf.SerializeList(nodes);
		_buf.WriteInt((int)storyType);
		_buf.WriteBool(hasService);
		_buf.WriteBool(has3D);
		_buf.WriteString(synopsis);
		_buf.WriteFloat(cameraMoveTime);
		_buf.WriteFloat(endMainPos.x);
		_buf.WriteFloat(endMainPos.y);
		_buf.WriteFloat(endMainPos.z);
		_buf.WriteFloat(endMainRot);
		_buf.WriteBool(dontSwitchPhasing);
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		nodes = _buf.DeSerializeList<StoryNodeConfig>();
		storyType = (EStoryMode)_buf.ReadInt();
		hasService = _buf.ReadBool();
		has3D = _buf.ReadBool();
		synopsis = _buf.ReadString();
		cameraMoveTime = _buf.ReadFloat();
		endMainPos = new Vector3(_buf.ReadFloat(), _buf.ReadFloat(), _buf.ReadFloat());
		endMainRot = _buf.ReadFloat();
		dontSwitchPhasing = _buf.ReadBool();
		for (int i = 0; i < nodes.Count; i++)
		{
			StoryNodeConfig storyNodeConfig = nodes.get_Item(i);
			id2Index.set_Item(storyNodeConfig.id, i);
		}
	}

	private void SetPropertyBeforeSerialize()
	{
		for (int i = 0; i < nodes.Count; i++)
		{
			StoryNodeConfig storyNodeConfig = nodes.get_Item(i);
			if (!storyNodeConfig.customConfig.ContainsKey(EStoryNodeType.Option) && !storyNodeConfig.customConfig.ContainsKey(EStoryNodeType.End) && storyNodeConfig.directJumpID == 0 && i < nodes.Count - 1)
			{
				storyNodeConfig.directJumpID = nodes.get_Item(i + 1).id;
			}
			if (storyNodeConfig.autoWait == 0f)
			{
				storyNodeConfig.autoWait = 2f;
			}
		}
		hasService = nodes.Exists((StoryNodeConfig rNode) => (rNode.customConfig.TryGetValue(EStoryNodeType.Option, out var value) && value is StoryNode_Option { choose: var choose } && choose.Exists((StoryChooseConfig x) =>
		{
			List<int> service = x.service;
			return service != null && service.Count > 0;
		})) || (rNode.customConfig.TryGetValue(EStoryNodeType.End, out var value2) && value2 is StoryNode_End storyNode_End && storyNode_End.service.Count > 0));
		has3D = nodes.Exists((StoryNodeConfig rNode) => rNode.customConfig.TryGetValue(EStoryNodeType.Timeline, out var value) && value is StoryNode_Timeline);
	}
}
