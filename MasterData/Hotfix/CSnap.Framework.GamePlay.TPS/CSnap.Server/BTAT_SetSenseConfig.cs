using System;
using CSnap.Core;
using CustomGamePlay;
using ParadoxNotion.Design;
using UnityEngine;
using UnityEngine.Serialization;

namespace CSnap.Server;

[Name("配置感官", 0)]
[Description("配置视觉，听觉，伤害感官")]
[Category("行为树/设置参数和状态")]
public class BTAT_SetSenseConfig : BT_ActionTask
{
	[Serializable]
	public enum EBTSenseSetType
	{
		AddOrUpdate,
		Delete
	}

	[Serializable]
	public enum EAISenseType
	{
		Sight,
		Hear,
		Damage
	}

	[Serializable]
	public struct FBTSenseConfig
	{
		[SerializeField]
		[Name("感官设置模式", 0)]
		public EBTSenseSetType SenseSetType;

		[Name("感官类型", 0)]
		[SerializeField]
		public EAISenseType SenseType;

		[NonSerialized]
		public BTAT_SetSenseConfig TaskNode;
	}

	[FormerlySerializedAs("SenseConfig")]
	[Name("感官列表", 0)]
	[SerializeField]
	public FBTSenseConfig SenseParam;

	[Name("感官参数（选择感官设置模式来创建）", 0)]
	[SerializeReference]
	[SerializeField]
	public AISenseConfig SenseConfig = new AISenseSightConfig();

	protected override void OnExecute()
	{
		base.OnExecute();
		AIPerceptionComponent component = Context.OwnerEntity.GetComponent<AIPerceptionComponent, Game>();
		if (component == null)
		{
			EndAction(success: false);
			return;
		}
		AISenseConfig aISenseConfig = null;
		bool flag = false;
		switch (SenseParam.SenseType)
		{
		case EAISenseType.Sight:
			aISenseConfig = AIPerceptionUtility.GetSenseConfig(Context.AttachedEntityWorld, component, PerceptionSourceType.kSenseSight);
			if (aISenseConfig == null)
			{
				aISenseConfig = new AISenseSightConfig();
				flag = true;
			}
			break;
		case EAISenseType.Hear:
			aISenseConfig = AIPerceptionUtility.GetSenseConfig(Context.AttachedEntityWorld, component, PerceptionSourceType.kSenseHearing);
			if (aISenseConfig == null)
			{
				aISenseConfig = new AISenseHearingConfig();
				flag = true;
			}
			break;
		case EAISenseType.Damage:
			aISenseConfig = AIPerceptionUtility.GetSenseConfig(Context.AttachedEntityWorld, component, PerceptionSourceType.kSenseDamage);
			if (aISenseConfig == null)
			{
				aISenseConfig = new AISenseDamageConfig();
				flag = true;
			}
			break;
		}
		if (SenseConfig != null)
		{
			if (SenseConfig.CloneTo(aISenseConfig) && Context.OwnerEntity.GetComponent<AIPerceptionListenerComponent, Game>().SourceType.HasFlag(aISenseConfig.SourceType))
			{
				AIPerceptionUtility.ConfigureSense(Context.AttachedEntityWorld, component, Context.OwnerEntity, aISenseConfig);
			}
		}
		else if (!flag)
		{
			component.SensesConfig.Remove(aISenseConfig);
		}
		EndAction(success: true);
	}
}
