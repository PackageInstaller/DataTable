using Azur.Core.Collection;
using Azur.Core.MMap;

namespace Lens.Gameplay.Modules.BigWorld;

[MinStoreCount(8)]
public class TrackGroupSelectElement : BaseElement
{
	private ConfigTTrackGroupSelectElementParams realConfig;

	public int whitelistTrackGroups { get; private set; }

	public int priority { get; private set; }

	public ConfigArray<ConfigSkillSubSkillPair> skillSubSkillPairs { get; private set; }

	public bool IsMatch(int skillId, int subSkillIndex)
	{
		if (skillSubSkillPairs == null || skillSubSkillPairs.Count == 0)
		{
			return false;
		}
		foreach (ConfigSkillSubSkillPair skillSubSkillPair in skillSubSkillPairs)
		{
			if (skillSubSkillPair.skillId == skillId)
			{
				if (skillSubSkillPair.subSkillIndex == -1)
				{
					return true;
				}
				if (skillSubSkillPair.subSkillIndex == subSkillIndex)
				{
					return true;
				}
			}
		}
		return false;
	}

	public override bool BeforeExecute()
	{
		base.BeforeExecute();
		return true;
	}

	public override void Execute()
	{
		base.Execute();
	}

	public override void RemoteExecute()
	{
		base.RemoteExecute();
	}

	public override void Parse(ConfigObject param, SkillSourceStruct source, CustomBattleVerifyInfo verifyInfo)
	{
		realConfig = param.ReadAs<ConfigTTrackGroupSelectElementParams>();
		ParseBase(realConfig, source, verifyInfo);
		ConfigTTrackGroupSelectElementParams configTTrackGroupSelectElementParams = realConfig;
		whitelistTrackGroups = configTTrackGroupSelectElementParams.whitelistTrackGroups;
		priority = configTTrackGroupSelectElementParams.priority;
		skillSubSkillPairs = configTTrackGroupSelectElementParams.skillSubSkillPairs;
		isLasting = true;
	}

	protected override void OnInitTotalTime()
	{
		totalTime = CheckIsForever(realConfig.time) / 1000.ToFloat();
	}

	public override void CopyTo(ref IElement element)
	{
		base.CopyTo(ref element);
		TrackGroupSelectElement obj = element as TrackGroupSelectElement;
		obj.whitelistTrackGroups = whitelistTrackGroups;
		obj.priority = priority;
		obj.skillSubSkillPairs = skillSubSkillPairs;
		obj.totalTime = totalTime;
	}

	protected override void OnReset_Internal()
	{
		base.OnReset_Internal();
		whitelistTrackGroups = 0;
		priority = 0;
		skillSubSkillPairs = default;
		totalTime = 0f;
	}
}
