using System;
using System.Xml;
using GF2.Data;
using UnityEngine;

public abstract class LTESpecialTargetTagChange : LevelTriggerEventBase
{
	protected const string LEBEKGDHCPB = "sub_type";

	private const string AAGJGMDONJL = "speical_target_tag";

	private const string LDGJKFOJDEF = "speical_target_tag_priority";

	private const string LOAGDBEAGJM = "speical_target_tag_change_mode";

	private const string IKDPCJHJKFP = "tag_stage_side";

	private const string GHMBEGCMOFI = "tag_effect_monster_group";

	[SerializeField]
	public FMGBEDBKIIL ChangeMode;

	[SerializeField]
	public SpecialTargetTag ChangeTag;

	[SerializeField]
	public int TagPriority;

	[SerializeField]
	public StageSide TagStageSide;

	[SerializeField]
	public string TagEffectMonsterGroup = "0";

	protected abstract IFFCNBNDFLM OKFIDNJMIKI { get; }

	public override bool DMCHJPCBMNL(int IHCHOJFOAAJ, XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		base.DMCHJPCBMNL(IHCHOJFOAAJ, JLAKIDBEJPC, JJFCCPGGFEN);
		if (string.IsNullOrEmpty(TagEffectMonsterGroup))
		{
			TagEffectMonsterGroup = "0";
		}
		string[] array = TagEffectMonsterGroup.Split(FOLNGIKNDAM.DLOCGCPIOLD);
		foreach (string text in array)
		{
			if ((BGAHCCKEKPJ.BKPHHALIIGF(text) != 0 && !NABCKELIEKA().Contains(BGAHCCKEKPJ.BKPHHALIIGF(text))) || NABCKELIEKA().Count == 0)
			{
				Debug.LogError("触发器中怪物组出错，编辑器怪物组中不包含：" + text);
				return false;
			}
		}
		PLDPOFHAAMB = JLAKIDBEJPC.CreateElement("TriggerEvent");
		JJFCCPGGFEN.AppendChild(PLDPOFHAAMB);
		PLDPOFHAAMB.SetAttribute("event_id", IHCHOJFOAAJ.ToString());
		PLDPOFHAAMB.SetAttribute("type", 25.ToString());
		PLDPOFHAAMB.SetAttribute("sub_type", OKFIDNJMIKI.ToString());
		PLDPOFHAAMB.SetAttribute("speical_target_tag", ChangeTag.ToString());
		PLDPOFHAAMB.SetAttribute("speical_target_tag_change_mode", ChangeMode.ToString());
		PLDPOFHAAMB.SetAttribute("speical_target_tag_priority", TagPriority.ToString());
		PLDPOFHAAMB.SetAttribute("tag_stage_side", TagStageSide.ToString());
		PLDPOFHAAMB.SetAttribute("tag_effect_monster_group", LLDKCAAJPLP.HEDNMDPMBHJ(TagEffectMonsterGroup).ToString());
		if (NPBGGGLFFCP(JLAKIDBEJPC, PLDPOFHAAMB))
		{
			return PCBMEIKEKJN(PLDPOFHAAMB);
		}
		return false;
	}

	protected abstract bool NPBGGGLFFCP(XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN);

	protected abstract void OIGKDPHKIDK(XmlElement JJFCCPGGFEN);

	public virtual void JABBKKAPEGH()
	{
	}

	public override void ELBNPJGENDB(int IHCHOJFOAAJ, XmlElement JJFCCPGGFEN)
	{
		base.ELBNPJGENDB(IHCHOJFOAAJ, JJFCCPGGFEN);
		if (int.Parse(JJFCCPGGFEN.GetAttribute("type")) == (int)GJPJBIGBCKM && JJFCCPGGFEN.HasAttribute("sub_type"))
		{
			ChangeTag = (SpecialTargetTag)Enum.Parse(typeof(SpecialTargetTag), JJFCCPGGFEN.GetAttribute("speical_target_tag"));
			ChangeMode = (FMGBEDBKIIL)Enum.Parse(typeof(FMGBEDBKIIL), JJFCCPGGFEN.GetAttribute("speical_target_tag_change_mode"));
			TagPriority = int.Parse(JJFCCPGGFEN.GetAttribute("speical_target_tag_priority"));
			TagStageSide = (StageSide)Enum.Parse(typeof(StageSide), JJFCCPGGFEN.GetAttribute("tag_stage_side"));
			if (string.IsNullOrEmpty(JJFCCPGGFEN.GetAttribute("tag_effect_monster_group")))
			{
				TagEffectMonsterGroup = "0";
			}
			else
			{
				TagEffectMonsterGroup = LLDKCAAJPLP.LACJACOKKGJ(JJFCCPGGFEN.GetAttribute("tag_effect_monster_group"));
			}
			OIGKDPHKIDK(JJFCCPGGFEN);
			PNHMAIMCHNL(JJFCCPGGFEN);
		}
	}

	protected override bool LGDINJHBNNH(XmlElement JJFCCPGGFEN)
	{
		string arg = $"{OKFIDNJMIKI},{ChangeTag},{ChangeMode},{TagPriority},{TagStageSide}";
		string arg2;
		if (string.IsNullOrEmpty(TagEffectMonsterGroup) || TagEffectMonsterGroup == "0")
		{
			arg2 = "0";
		}
		else
		{
			TagEffectMonsterGroup.Split(FOLNGIKNDAM.DLOCGCPIOLD);
			arg2 = string.Format("{0}", LLDKCAAJPLP.HEDNMDPMBHJ(TagEffectMonsterGroup, ',', ":").ToString());
		}
		string arg3 = JHKKNKAGODL();
		JJFCCPGGFEN.SetAttribute("func", 18.ToString());
		JJFCCPGGFEN.SetAttribute("args", $"{arg},{arg3}|{arg2}");
		return true;
	}

	public override void FAGHHFMMNLH(XmlElement DMLAAAJAFLL, BKMHGHJGIKD OEOMIOFHMKD)
	{
		GJPJBIGBCKM = FNPCDMBDLHL.eSpecialTargetTagChange;
		base.FAGHHFMMNLH(DMLAAAJAFLL, OEOMIOFHMKD);
	}

	protected abstract string JHKKNKAGODL();
}
