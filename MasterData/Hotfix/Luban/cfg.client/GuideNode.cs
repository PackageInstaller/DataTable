using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.client;

public sealed class GuideNode : BeanBase
{
	public readonly int ID;

	public readonly string Type;

	public readonly int GuideGroupId;

	public readonly int GuideStepId;

	public readonly Dictionary<string, int> PreNodes;

	public readonly Dictionary<string, int> PostNodes;

	public readonly string UIName;

	public readonly int IntParam1;

	public readonly int IntParam2;

	public readonly int IntParam3;

	public readonly int IntParam4;

	public readonly int IntParam5;

	public readonly float FloatParam1;

	public readonly float FloatParam2;

	public readonly float FloatParam3;

	public readonly string StringParam1;

	public readonly string StringParam2;

	public readonly string StringParam3;

	public readonly bool BoolParam1;

	public readonly bool BoolParam2;

	public readonly bool BoolParam3;

	public readonly bool BoolParam4;

	public readonly bool BoolParam5;

	public readonly int[] IntArray1;

	public readonly int[] IntArray2;

	public readonly float[] FloatArray1;

	public readonly float[] FloatArray2;

	public const int __ID__ = -2005474149;

	public GuideNode(ByteBuf _buf)
	{
		ID = _buf.ReadInt();
		Type = _buf.ReadString();
		GuideGroupId = _buf.ReadInt();
		GuideStepId = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		PreNodes = new Dictionary<string, int>(num * 3 / 2);
		for (int i = 0; i < num; i++)
		{
			string key = _buf.ReadString();
			int value = _buf.ReadInt();
			PreNodes.Add(key, value);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		PostNodes = new Dictionary<string, int>(num2 * 3 / 2);
		for (int j = 0; j < num2; j++)
		{
			string key2 = _buf.ReadString();
			int value2 = _buf.ReadInt();
			PostNodes.Add(key2, value2);
		}
		UIName = _buf.ReadString();
		IntParam1 = _buf.ReadInt();
		IntParam2 = _buf.ReadInt();
		IntParam3 = _buf.ReadInt();
		IntParam4 = _buf.ReadInt();
		IntParam5 = _buf.ReadInt();
		FloatParam1 = _buf.ReadFloat();
		FloatParam2 = _buf.ReadFloat();
		FloatParam3 = _buf.ReadFloat();
		StringParam1 = _buf.ReadString();
		StringParam2 = _buf.ReadString();
		StringParam3 = _buf.ReadString();
		BoolParam1 = _buf.ReadBool();
		BoolParam2 = _buf.ReadBool();
		BoolParam3 = _buf.ReadBool();
		BoolParam4 = _buf.ReadBool();
		BoolParam5 = _buf.ReadBool();
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		IntArray1 = new int[num3];
		for (int k = 0; k < num3; k++)
		{
			int num4 = _buf.ReadInt();
			IntArray1[k] = num4;
		}
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		IntArray2 = new int[num5];
		for (int l = 0; l < num5; l++)
		{
			int num6 = _buf.ReadInt();
			IntArray2[l] = num6;
		}
		int num7 = Math.Min(_buf.ReadSize(), _buf.Size);
		FloatArray1 = new float[num7];
		for (int m = 0; m < num7; m++)
		{
			float num8 = _buf.ReadFloat();
			FloatArray1[m] = num8;
		}
		int num9 = Math.Min(_buf.ReadSize(), _buf.Size);
		FloatArray2 = new float[num9];
		for (int n = 0; n < num9; n++)
		{
			float num10 = _buf.ReadFloat();
			FloatArray2[n] = num10;
		}
	}

	public static GuideNode DeserializeGuideNode(ByteBuf _buf)
	{
		return new GuideNode(_buf);
	}

	public override int GetTypeId()
	{
		return -2005474149;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ ID:" + ID + ",Type:" + Type + ",GuideGroupId:" + GuideGroupId + ",GuideStepId:" + GuideStepId + ",PreNodes:" + StringUtil.CollectionToString(PreNodes) + ",PostNodes:" + StringUtil.CollectionToString(PostNodes) + ",UIName:" + UIName + ",IntParam1:" + IntParam1 + ",IntParam2:" + IntParam2 + ",IntParam3:" + IntParam3 + ",IntParam4:" + IntParam4 + ",IntParam5:" + IntParam5 + ",FloatParam1:" + FloatParam1 + ",FloatParam2:" + FloatParam2 + ",FloatParam3:" + FloatParam3 + ",StringParam1:" + StringParam1 + ",StringParam2:" + StringParam2 + ",StringParam3:" + StringParam3 + ",BoolParam1:" + BoolParam1 + ",BoolParam2:" + BoolParam2 + ",BoolParam3:" + BoolParam3 + ",BoolParam4:" + BoolParam4 + ",BoolParam5:" + BoolParam5 + ",IntArray1:" + StringUtil.CollectionToString(IntArray1) + ",IntArray2:" + StringUtil.CollectionToString(IntArray2) + ",FloatArray1:" + StringUtil.CollectionToString(FloatArray1) + ",FloatArray2:" + StringUtil.CollectionToString(FloatArray2) + ",}";
	}
}
