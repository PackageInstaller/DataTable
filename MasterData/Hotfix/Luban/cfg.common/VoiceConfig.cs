using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;

namespace cfg.common;

public sealed class VoiceConfig : BeanBase
{
	public readonly int Id;

	public readonly int HeroID;

	public readonly int SkinID;

	public readonly string Voice;

	public readonly string Voice3P;

	public readonly int GlobalCDGroup;

	public readonly int GlobalCD;

	public readonly int Cooldown;

	public readonly int Group;

	public readonly int VoiceProbability;

	public readonly int TriggerType;

	public readonly string[] TriggerTypeCondition;

	public readonly int? LanguageId;

	public readonly int[][] Condition;

	public readonly int Voicelimit;

	public readonly int Voicetype;

	public readonly int AudioRange;

	public readonly List<int> TargetFilters;

	public readonly int Priority;

	public const int __ID__ = 1565008753;

	public VoiceConfig(ByteBuf _buf)
	{
		Id = _buf.ReadInt();
		HeroID = _buf.ReadInt();
		SkinID = _buf.ReadInt();
		Voice = _buf.ReadString();
		Voice3P = _buf.ReadString();
		GlobalCDGroup = _buf.ReadInt();
		GlobalCD = _buf.ReadInt();
		Cooldown = _buf.ReadInt();
		Group = _buf.ReadInt();
		VoiceProbability = _buf.ReadInt();
		TriggerType = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		TriggerTypeCondition = new string[num];
		for (int i = 0; i < num; i++)
		{
			string text = _buf.ReadString();
			TriggerTypeCondition[i] = text;
		}
		if (_buf.ReadBool())
		{
			LanguageId = _buf.ReadInt();
		}
		else
		{
			LanguageId = null;
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		Condition = new int[num2][];
		for (int j = 0; j < num2; j++)
		{
			int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
			int[] array = new int[num3];
			for (int k = 0; k < num3; k++)
			{
				int num4 = _buf.ReadInt();
				array[k] = num4;
			}
			Condition[j] = array;
		}
		Voicelimit = _buf.ReadInt();
		Voicetype = _buf.ReadInt();
		AudioRange = _buf.ReadInt();
		int num5 = Math.Min(_buf.ReadSize(), _buf.Size);
		TargetFilters = new List<int>(num5);
		for (int l = 0; l < num5; l++)
		{
			int item = _buf.ReadInt();
			TargetFilters.Add(item);
		}
		Priority = _buf.ReadInt();
	}

	public static VoiceConfig DeserializeVoiceConfig(ByteBuf _buf)
	{
		return new VoiceConfig(_buf);
	}

	public override int GetTypeId()
	{
		return 1565008753;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		return "{ id:" + Id + ",heroID:" + HeroID + ",skinID:" + SkinID + ",voice:" + Voice + ",voice3P:" + Voice3P + ",globalCDGroup:" + GlobalCDGroup + ",globalCD:" + GlobalCD + ",cooldown:" + Cooldown + ",group:" + Group + ",voiceProbability:" + VoiceProbability + ",triggerType:" + TriggerType + ",triggerTypeCondition:" + StringUtil.CollectionToString(TriggerTypeCondition) + ",languageId:" + LanguageId + ",condition:" + StringUtil.CollectionToString(Condition) + ",voicelimit:" + Voicelimit + ",voicetype:" + Voicetype + ",audioRange:" + AudioRange + ",targetFilters:" + StringUtil.CollectionToString(TargetFilters) + ",priority:" + Priority + ",}";
	}
}
