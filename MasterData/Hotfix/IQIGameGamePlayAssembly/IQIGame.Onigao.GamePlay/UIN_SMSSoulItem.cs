using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_SMSSoulItem : UIBaseNode
{
	protected class UIB_UIN_SMSSoulItem
	{
		public GameObject image_Background_Normol { get; protected set; }

		public GameObject image_Background_Like { get; protected set; }

		public ExImage image_Head { get; protected set; }

		public ExText text_Name { get; protected set; }

		public ExText text_World { get; protected set; }

		public GameObject icon_sms { get; protected set; }

		public GameObject icon_Gift { get; protected set; }

		public GameObject icon_Task { get; protected set; }

		public GameObject icon_Email { get; protected set; }

		public ExText text_EmailNum { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("image_Background_Normol", out var value);
			image_Background_Normol = value;
			__binding.TryGetVariableValue<GameObject>("image_Background_Like", out var value2);
			image_Background_Like = value2;
			__binding.TryGetVariableValue<ExImage>("image_Head", out var value3);
			image_Head = value3;
			__binding.TryGetVariableValue<ExText>("text_Name", out var value4);
			text_Name = value4;
			__binding.TryGetVariableValue<ExText>("text_World", out var value5);
			text_World = value5;
			__binding.TryGetVariableValue<GameObject>("icon_sms", out var value6);
			icon_sms = value6;
			__binding.TryGetVariableValue<GameObject>("icon_Gift", out var value7);
			icon_Gift = value7;
			__binding.TryGetVariableValue<GameObject>("icon_Task", out var value8);
			icon_Task = value8;
			__binding.TryGetVariableValue<GameObject>("icon_Email", out var value9);
			icon_Email = value9;
			__binding.TryGetVariableValue<ExText>("text_EmailNum", out var value10);
			text_EmailNum = value10;
		}
	}

	protected UIB_UIN_SMSSoulItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_SMSSoulItem();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	public void SetData(SmsSenderData smsSenderData)
	{
		Show();
		CfgSMSNpc cfgSMSNpc = TableCenter.smsNpc.Get(smsSenderData.npcId);
		if (cfgSMSNpc.Type == 1)
		{
			GameDataCenter.PlayerData.soul.TryGetSoul(smsSenderData.npcId, out var soulData);
			CfgSoul cfgSoul = TableCenter.soul.Get(soulData.cid);
			ui.text_Name.text = cfgSoul.Name;
			int num = soulData.skinCid;
			if (num <= 0)
			{
				num = cfgSoul.DefaultSkin;
			}
			CfgSkin cfgSkin = TableCenter.skin.Get(num);
			SetImageSprite(ui.image_Head, cfgSkin.LittleStoryHeadIcon_fullPath);
		}
		else
		{
			ui.text_Name.text = cfgSMSNpc.Id.ToString();
			SetImageSprite(ui.image_Head, cfgSMSNpc.HeadImage);
		}
		ui.text_World.text = Singleton<SMSModule>.Instance.GetSMSPreviewText(smsSenderData.npcId);
		RefreshIconTag(smsSenderData.npcId);
	}

	private void RefreshIconTag(int npcId)
	{
		ui.icon_sms.SetActive(value: false);
		ui.icon_Gift.SetActive(value: false);
		ui.icon_Task.SetActive(value: false);
		ui.icon_Email.SetActive(value: false);
		ui.text_EmailNum.text = string.Empty;
		SMSModule instance = Singleton<SMSModule>.Instance;
		int currentSmsId = instance.GetCurrentSmsId(npcId);
		if (currentSmsId <= 0 || instance.IsSmsFinished(currentSmsId))
		{
			ui.icon_sms.SetActive(instance.GetActiveSmsList(npcId).Count > 0);
			return;
		}
		CfgSMS cfgSMS = TableCenter.sms.Get(currentSmsId);
		if (cfgSMS != null)
		{
			if (cfgSMS.QuestID > 0)
			{
				ui.icon_Task.SetActive(value: true);
			}
			else if (cfgSMS.Type == 1)
			{
				ui.text_EmailNum.text = instance.GetUnreadSpecialSmsCount(npcId).ToString();
				ui.icon_Email.SetActive(value: true);
			}
			else if (cfgSMS.ClaimReward.Count > 0)
			{
				ui.icon_Gift.SetActive(value: true);
			}
			else
			{
				ui.icon_sms.SetActive(value: true);
			}
		}
	}
}
