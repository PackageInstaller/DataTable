using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

public sealed class MainCityServiceFactory
{
	public static BaseNonLevelServiceTrigger CreateTrigger(MainCityServiceConfig config)
	{
		BaseNonLevelServiceTrigger baseNonLevelServiceTrigger = null;
		switch (config.triggerType)
		{
		case MainCityTriggerType.Interact:
		case MainCityTriggerType.NavigationArrived:
			baseNonLevelServiceTrigger = ClassPool.Get<TrigMCGeneral>();
			break;
		case MainCityTriggerType.MoveInRange:
			baseNonLevelServiceTrigger = ClassPool.Get<TrigMCMoveInRange>();
			break;
		case MainCityTriggerType.Area:
			baseNonLevelServiceTrigger = ClassPool.Get<TrigMCArea>();
			break;
		case MainCityTriggerType.SpeechBubbleEnd:
			baseNonLevelServiceTrigger = ClassPool.Get<TrigMCSpeechBubbleEnd>();
			break;
		default:
			LogicLog.LogFatal($"不支持触发类型：{config.triggerType}");
			break;
		}
		baseNonLevelServiceTrigger?.Init((int)config.triggerType, config.triggerParams);
		return baseNonLevelServiceTrigger;
	}

	public static BaseNonLevelExecution CreateExecution(CfgNonLevelExecution cfgExecution)
	{
		BaseNonLevelExecution baseNonLevelExecution = NewExecution(cfgExecution.Type);
		if (baseNonLevelExecution != null)
		{
			baseNonLevelExecution.Init(cfgExecution);
			return baseNonLevelExecution;
		}
		return baseNonLevelExecution;
	}

	public static BaseNonLevelExecution NewExecution(int type)
	{
		return ((NonLevelExecutionType)type) switch
		{
			NonLevelExecutionType.Teleport => (BaseNonLevelExecution)ClassPool<ExecMCTeleport>.Get(), 
			NonLevelExecutionType.ShowSpeechBubble => ClassPool<ExecMCShowSpeechBubble>.Get(), 
			NonLevelExecutionType.PlayEntityAnimation => ClassPool<ExecMCPlayEntityAnimation>.Get(), 
			NonLevelExecutionType.PlayEffect => ClassPool<ExecMCPlayEffect>.Get(), 
			NonLevelExecutionType.EnterLevel => ClassPool<ExecMCEnterLevel>.Get(), 
			NonLevelExecutionType.StartSmallTheatre => ClassPool<ExecMCStartSmallTheatre>.Get(), 
			NonLevelExecutionType.ShowEntityDescriptionUI => ClassPool<ExecMCShowEntityDescriptionUI>.Get(), 
			NonLevelExecutionType.ShowFoodExchangeUI => ClassPool<ExecMCFoodExchangeUI>.Get(), 
			NonLevelExecutionType.StartEntityNavigation => ClassPool<ExecMCStartEntityNavigation>.Get(), 
			NonLevelExecutionType.StartSerialSpeechBubbleStory => ClassPool<ExecMCStartSerialSpeechBubbleStory>.Get(), 
			_ => null, 
		};
	}

	public static void ReleaseExecution(BaseNonLevelExecution execution)
	{
		ClassPool.PutAutoType(execution);
	}
}
