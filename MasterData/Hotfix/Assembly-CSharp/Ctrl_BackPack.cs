using System;
using System.Collections.Generic;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.GameModules.MessageModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.Model;
using HttpProto;

public class Ctrl_BackPack : UIController<BackPackModel>
{
	protected override void SubscribeSignal()
	{
	}

	protected override void UnsubscribeSignal()
	{
	}

	public void DoSellFunc(List<CompItemData> sellList, Action action)
	{
		List<VecLongInt> list = new List<VecLongInt>();
		if (sellList != null)
		{
			foreach (CompItemData sell in sellList)
			{
				list.Add(new VecLongInt(sell.Proto.itemId, 1));
			}
		}
		if (list.Count != 0)
		{
			Singleton<PlayerManager>.Get().Master.PackageSubSystem.Request_Package__decompose(list, (ProtoData_Item[] protoDataItems) =>
			{
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.ShowRewardListTip(protoDataItems);
				action?.Invoke();
			});
		}
	}

	public void DoUseOptionalGift(ProtoData_Item itemData, int itemId, int useNum = 1)
	{
		if (itemData != null && itemData.Csv != null && itemData.Csv.itemType == 106)
		{
			Singleton<PlayerManager>.Get().Master.PackageSubSystem.Request_Package__selectOptionalGift(itemData.cItemId, useNum, new List<int> { itemId }, (ProtoData_Item[] protoDataItems) =>
			{
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.ShowRewardListTip(protoDataItems);
				Singleton<SignalManager>.Get().Find<Signal_BackPack_SwitchPage>()?.Invoke(0);
			});
		}
	}

	public void DoUse(CompItemData itemData, int useNum = 1)
	{
		if (itemData.Proto == null)
		{
			return;
		}
		switch (itemData.Item.itemType)
		{
		case 201:
		{
			int rest = Singleton<SignRewardManager>.Get().MonthlyCardRestDay;
			Singleton<PlayerManager>.Get().Master.PackageSubSystem.Request_Package__consume(itemData.Item.ID, useNum, (ProtoData_Item[] protoDataItems) =>
			{
				int restNew = Singleton<SignRewardManager>.Get().MonthlyCardRestDay;
				CommonUI.ShowRewardList(protoDataItems, null, null, () =>
				{
					CommonUI.ShowCommonTips(new CommonTips_Data
					{
						_title = GLMisc.StringText("UI_BackPack_UseMonthCardText1"),
						_text = GLMisc.StringText("UI_BackPack_UseMonthCardText2", rest.ToString(), restNew.ToString()),
						sureStr = GLMisc.StringText("UI_BackPack_UseMonthCardText3"),
						_sure = () =>
						{
							HelperGotoUI.Go(34 + ";1");
						}
					});
				});
				Singleton<SignalManager>.Get().Find<Signal_BackPack_SwitchPage>()?.Invoke(0);
			});
			break;
		}
		case 202:
		{
			PassportModel model = Singleton<DataModelManager>.Get().GetModel<PassportModel>();
			if (!model.IsPassportOpen())
			{
				CommonUI.ShowFloatText(GLMisc.StringText("UI_BackPack_UsePassportText1"));
				break;
			}
			if (model.Advance == 2)
			{
				CommonUI.ShowFloatText(GLMisc.StringText("UI_BackPack_UsePassportText2"));
				break;
			}
			Action useItemAction = () =>
			{
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.Request_Package__consume(itemData.Item.ID, useNum, (ProtoData_Item[] protoDataItems) =>
				{
					CommonUI.ShowRewardList(protoDataItems, null, null, () =>
					{
						CommonUI.ShowCommonTips(new CommonTips_Data
						{
							_title = GLMisc.StringText("UI_BackPack_UsePassportText3"),
							_text = GLMisc.StringText("UI_BackPack_UsePassportText4"),
							sureStr = GLMisc.StringText("UI_BackPack_UseMonthCardText3"),
							_sure = () =>
							{
								HelperGotoUI.Go(35.ToString());
							}
						});
					});
					Singleton<SignalManager>.Get().Find<Signal_BackPack_SwitchPage>()?.Invoke(0);
				});
			};
			Action action = () =>
			{
				int num = model.GetPassportRemainTime().Days + 1;
				if (num <= 7)
				{
					CommonUI.ShowCommonTips(new CommonTips_Data
					{
						_title = GLMisc.StringText("UI_BackPack_UsePassportText5"),
						_text = GLMisc.StringText("UI_BackPack_UsePassportText6", num.ToString()),
						sureStr = GLMisc.StringText("UI_BackPack_UsePassportText7"),
						_sure = useItemAction
					});
				}
				else
				{
					useItemAction();
				}
			};
			if (model.Advance == 1)
			{
				if (itemData.Item.ID == 608)
				{
					CommonUI.ShowFloatText(GLMisc.StringText("UI_BackPack_UsePassportText8"));
					break;
				}
				CommonUI.ShowCommonTips(new CommonTips_Data
				{
					_title = GLMisc.StringText("UI_BackPack_UsePassportText5"),
					_text = GLMisc.StringText("UI_BackPack_UsePassportText9"),
					sureStr = GLMisc.StringText("UI_BackPack_UsePassportText7"),
					_sure = action
				});
			}
			else
			{
				action();
			}
			break;
		}
		case 6:
			if (!CheckStaminaItemUseLimit(itemData, useNum))
			{
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.Request_Package__consume(itemData.Item.ID, useNum, (ProtoData_Item[] protoDataItems) =>
				{
					Singleton<PlayerManager>.Get().Master.PackageSubSystem.ShowRewardListTip(protoDataItems);
					Singleton<SignalManager>.Get().Find<Signal_Flush_ExchangeStamina_RefreshPanel>()?.Invoke();
					Singleton<SignalManager>.Get().Find<Signal_BackPack_SwitchPage>()?.Invoke(0);
				});
			}
			break;
		}
	}

	private bool CheckStaminaItemUseLimit(CompItemData itemData, int useNum = 1)
	{
		List<int> staminiaItems = DataMisc.GetStaminiaItems();
		int iD = itemData.Item.ID;
		if (staminiaItems.Contains(iD))
		{
			int stamina = Singleton<PlayerManager>.Get().Master.Stamina;
			if (useNum * DataMisc.GetItemStaminaValue(iD) + stamina > 999)
			{
				CommonUI.ShowFloatText(Localization.Get("UI_Item_StaminaMax"));
				return true;
			}
		}
		return false;
	}
}
