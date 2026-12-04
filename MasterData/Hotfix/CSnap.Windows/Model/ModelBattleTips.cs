using System.Collections.Generic;
using System.Text;
using CSnap.Client;
using CSnap.Core;
using CSnap.Gameplay;
using Google.Protobuf;
using Google.Protobuf.Collections;
using ProtoCsmsg;
using ProtoObject;
using cfg.client;
using cfg.common;

namespace Model;

public class ModelBattleTips : ModelBase
{
	protected override void Ctor()
	{
		Signals.Get<InGameTipsSignal>().AddListener(OnInGameTipsSignal);
		Signals.Get<InGameAudioSignal>().AddListener(OnInGameAudioSignal);
		BindServerMessage(typeof(SC_NotifyTip), On_SC_NotifyTip);
	}

	protected override void Dtor()
	{
		Signals.Get<InGameTipsSignal>().RemoveListener(OnInGameTipsSignal);
		Signals.Get<InGameAudioSignal>().RemoveListener(OnInGameAudioSignal);
		UnbindServerMessage(typeof(SC_NotifyTip), On_SC_NotifyTip);
	}

	protected override void OnReset()
	{
	}

	public void OnInGameTipsSignal(E_INGAME_TIPS_TYPE type, BroadcastParamData data)
	{
		BattleTipsController.Instance.AddInGameTips(type, data);
	}

	public void OnInGameAudioSignal(int audioId)
	{
		BattleTipsController.Instance.AddAudio(audioId);
	}

	private void On_SC_NotifyTip(IMessage iMsg)
	{
		SC_NotifyTip sC_NotifyTip = (SC_NotifyTip)iMsg;
		if (sC_NotifyTip.Id != 2007)
		{
			return;
		}
		TipsConfig tipsConfig = PbConfigManager.GetTables().TbTipsConfig.Get(sC_NotifyTip.Id);
		if (tipsConfig == null || sC_NotifyTip.Params == null)
		{
			return;
		}
		int num = tipsConfig.ParamType.Count;
		string[] array = new string[num];
		if (sC_NotifyTip.Id == 2007 || sC_NotifyTip.Id == 2008)
		{
			num = 2;
		}
		if (sC_NotifyTip.Params.Count < num)
		{
			return;
		}
		for (int i = 0; i < num; i++)
		{
			switch ((TIPS_PARAM_TYPE)tipsConfig.ParamType.get_Item(i))
			{
			case TIPS_PARAM_TYPE.TipsPtInt32Num:
				array[i] = IntToStringCache.ToStringCached(sC_NotifyTip.Params.get_Item(i).I32);
				break;
			case TIPS_PARAM_TYPE.TipsPtInt64Num:
				array[i] = sC_NotifyTip.Params.get_Item(i).I64.ToString();
				break;
			case TIPS_PARAM_TYPE.TipsPtItemMap:
			{
				MapField<int, long> items = sC_NotifyTip.Params.get_Item(i).Items;
				StringBuilder stringBuilder = new StringBuilder();
				foreach (KeyValuePair<int, long> item in items)
				{
					ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(item.Key);
					if (itemsBase != null)
					{
						LocalizationManager.Instance.TryGetLanguage((ulong)itemsBase.Name, out var value);
						stringBuilder.Append(" ");
						stringBuilder.Append(value);
						stringBuilder.Append("X");
						stringBuilder.Append(item.Value);
						stringBuilder.Append(" ");
					}
				}
				array[i] = stringBuilder.ToString();
				stringBuilder.Clear();
				break;
			}
			case TIPS_PARAM_TYPE.TipsPtBehaviorLimit:
			{
				CreditBehaviorLimit creditBehaviorLimit = PbConfigManager.GetTables().TbCreditBehaviorLimit.Get(sC_NotifyTip.Params.get_Item(i).I32);
				if (creditBehaviorLimit != null)
				{
					array[i] = LocalizationManager.Instance.GetLanguage((ulong)creditBehaviorLimit.Describe);
				}
				break;
			}
			default:
				array[i] = UIUtils.ClientDisplayUserName(sC_NotifyTip.Params.get_Item(i).Str);
				break;
			}
		}
		if (tipsConfig.Content > 0)
		{
			LocalizationManager.Instance.TryGetLanguage((ulong)tipsConfig.Content.Value, out var value2);
			string format = value2;
			object[] args = array;
			string message = string.Format(format, args);
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(message);
		}
	}
}
