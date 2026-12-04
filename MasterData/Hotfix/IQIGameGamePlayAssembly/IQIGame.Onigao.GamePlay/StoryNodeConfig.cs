using System;
using System.Collections.Generic;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public class StoryNodeConfig : SerializeCustomConfig
{
	public int id;

	public long guid;

	public string remark;

	public float autoWait;

	public float forceNext;

	public int directJumpID;

	public SortedDictionary<EStoryNodeType, SerializeCustomConfig> customConfig = new SortedDictionary<EStoryNodeType, SerializeCustomConfig>();

	public override void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(id);
		_buf.WriteLong(guid);
		_buf.WriteString(remark);
		_buf.WriteInt(directJumpID);
		_buf.WriteFloat(autoWait);
		_buf.WriteFloat(forceNext);
		_buf.WriteInt(customConfig.Count);
		foreach (KeyValuePair<EStoryNodeType, SerializeCustomConfig> item in customConfig)
		{
			_buf.WriteInt((int)item.Key);
			_buf.SerializeObject(item.Value);
		}
	}

	public override void DeSerialize(ByteBuf _buf)
	{
		id = _buf.ReadInt();
		guid = _buf.ReadLong();
		remark = _buf.ReadString();
		directJumpID = _buf.ReadInt();
		autoWait = _buf.ReadFloat();
		forceNext = _buf.ReadFloat();
		int num = _buf.ReadInt();
		for (int i = 0; i < num; i++)
		{
			EStoryNodeType eStoryNodeType = (EStoryNodeType)_buf.ReadInt();
			SerializeCustomConfig rObject = eStoryNodeType.CreateNodeConfig();
			_buf.DeSerializeObject(ref rObject);
			try
			{
				customConfig.Add(eStoryNodeType, rObject);
			}
			catch (Exception ex)
			{
				LogGame.LogError($"加载剧情{id}失败" + ex);
			}
		}
	}
}
