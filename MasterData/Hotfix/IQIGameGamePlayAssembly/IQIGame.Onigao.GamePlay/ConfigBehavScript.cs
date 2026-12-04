using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.BehavScript)]
public class ConfigBehavScript : ISerializeByteBuf
{
	public const short StartId = 1;

	public Dictionary<short, ConfigBehavScriptNode> nodes;

	public int loopCount;

	public string nextScript;

	private int cachedLoopStartId = -2;

	public ConfigBehavScriptNode GetStartNode()
	{
		if (nodes.TryGetValue(1, out var value))
		{
			return value;
		}
		return null;
	}

	public int GetLoopStartId()
	{
		if (cachedLoopStartId == -2)
		{
			HashSet<short> hashSet = new HashSet<short>();
			foreach (ConfigBehavScriptNode value in nodes.Values)
			{
				hashSet.Add(value.id);
				if (hashSet.Contains(value.nextId))
				{
					cachedLoopStartId = value.nextId;
					break;
				}
			}
			if (cachedLoopStartId == -2)
			{
				cachedLoopStartId = -1;
			}
		}
		return cachedLoopStartId;
	}

	public void Serialize(ByteBuf _buf)
	{
		SerializeByteBufUtilExt.SerializeDictInt16ConfigBehavScriptNode(_buf, nodes);
		_buf.WriteInt(loopCount);
		_buf.WriteString(nextScript);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		nodes = SerializeByteBufUtilExt.DeserializeDictInt16ConfigBehavScriptNode(_buf);
		loopCount = _buf.ReadInt();
		nextScript = _buf.ReadString();
	}
}
