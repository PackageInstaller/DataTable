using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

public class BehaviorTreeNodeConfig : ISerializeByteBuf
{
	public string nodeName;

	public NodeType nodeType;

	public List<BehaviorTreeNodeConfig> children = new List<BehaviorTreeNodeConfig>();

	public NodeCustomConfig customConfig;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteString(nodeName);
		_buf.WriteInt((int)nodeType);
		_buf.SerializeList(children);
		_buf.SerializeObject(customConfig);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		nodeName = _buf.ReadString();
		nodeType = (NodeType)_buf.ReadInt();
		children = _buf.DeSerializeList<BehaviorTreeNodeConfig>();
		customConfig = HomeLandBehaviorTreeUtils.DeSerializeListConfig(nodeType, _buf);
	}
}
