using System;
using System.Collections.Generic;
using Luban;
using Luban.Serialization;
using UnityEngine;

namespace cfg.common;

public sealed class dialogueConfig : BeanBase
{
	public readonly int Id;

	public readonly int Group;

	public readonly int Type;

	public readonly string BgPrefab;

	public readonly string IconPrefab;

	public readonly string TxtPrefab;

	public readonly int Sender;

	public readonly int Icon;

	public readonly int IconPlace;

	public readonly List<float> IconPlaceCfg;

	public readonly List<float> IconSize;

	public readonly int? Content;

	public readonly float Time;

	public readonly int Skip;

	public readonly string Voice;

	public readonly float VoiceTime;

	public readonly int DialoguePlace;

	public readonly Vector2 DialoguePos;

	public readonly List<float> DialoguePlaceCfg;

	public readonly List<float> DialogueSize;

	public readonly int ShowAnim;

	public const int __ID__ = -877854307;

	public dialogueConfig(ByteBuf _buf)
	{
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		Id = _buf.ReadInt();
		Group = _buf.ReadInt();
		Type = _buf.ReadInt();
		BgPrefab = _buf.ReadString();
		IconPrefab = _buf.ReadString();
		TxtPrefab = _buf.ReadString();
		Sender = _buf.ReadInt();
		Icon = _buf.ReadInt();
		IconPlace = _buf.ReadInt();
		int num = Math.Min(_buf.ReadSize(), _buf.Size);
		IconPlaceCfg = new List<float>(num);
		for (int i = 0; i < num; i++)
		{
			float item = _buf.ReadFloat();
			IconPlaceCfg.Add(item);
		}
		int num2 = Math.Min(_buf.ReadSize(), _buf.Size);
		IconSize = new List<float>(num2);
		for (int j = 0; j < num2; j++)
		{
			float item2 = _buf.ReadFloat();
			IconSize.Add(item2);
		}
		if (_buf.ReadBool())
		{
			Content = _buf.ReadInt();
		}
		else
		{
			Content = null;
		}
		Time = _buf.ReadFloat();
		Skip = _buf.ReadInt();
		Voice = _buf.ReadString();
		VoiceTime = _buf.ReadFloat();
		DialoguePlace = _buf.ReadInt();
		DialoguePos = ExternalTypeUtil.NewVector2(vec2.Deserializevec2(_buf));
		int num3 = Math.Min(_buf.ReadSize(), _buf.Size);
		DialoguePlaceCfg = new List<float>(num3);
		for (int k = 0; k < num3; k++)
		{
			float item3 = _buf.ReadFloat();
			DialoguePlaceCfg.Add(item3);
		}
		int num4 = Math.Min(_buf.ReadSize(), _buf.Size);
		DialogueSize = new List<float>(num4);
		for (int l = 0; l < num4; l++)
		{
			float item4 = _buf.ReadFloat();
			DialogueSize.Add(item4);
		}
		ShowAnim = _buf.ReadInt();
	}

	public static dialogueConfig DeserializedialogueConfig(ByteBuf _buf)
	{
		return new dialogueConfig(_buf);
	}

	public override int GetTypeId()
	{
		return -877854307;
	}

	public void ResolveRef(Tables tables)
	{
	}

	public override string ToString()
	{
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		return "{ id:" + Id + ",group:" + Group + ",type:" + Type + ",bgPrefab:" + BgPrefab + ",iconPrefab:" + IconPrefab + ",txtPrefab:" + TxtPrefab + ",sender:" + Sender + ",icon:" + Icon + ",iconPlace:" + IconPlace + ",iconPlaceCfg:" + StringUtil.CollectionToString(IconPlaceCfg) + ",iconSize:" + StringUtil.CollectionToString(IconSize) + ",content:" + Content + ",time:" + Time + ",skip:" + Skip + ",voice:" + Voice + ",voiceTime:" + VoiceTime + ",dialoguePlace:" + DialoguePlace + ",dialoguePos:" + ((object)DialoguePos/*cast due to constrained. prefix*/).ToString() + ",dialoguePlaceCfg:" + StringUtil.CollectionToString(DialoguePlaceCfg) + ",dialogueSize:" + StringUtil.CollectionToString(DialogueSize) + ",showAnim:" + ShowAnim + ",}";
	}
}
