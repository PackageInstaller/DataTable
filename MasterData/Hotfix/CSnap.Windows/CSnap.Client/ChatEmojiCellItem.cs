using System;
using System.Collections;
using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using Entitas;
using Main.Client;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class ChatEmojiCellItem : AUILoopCell
{
	private MonoChatEmojiItem monoData;

	private UIButton btn_self;

	private bool isAction;

	private ChatEmojiCfg m_data;

	public override void OnInitCell()
	{
		base.OnInitCell();
		if (monoData == null)
		{
			monoData = GetComponent<MonoChatEmojiItem>();
			btn_self = GetComponent<UIButton>();
		}
		if (btn_self != null)
		{
			btn_self.onClick.AddListener(OnClick);
			UIButton uIButton = btn_self;
			uIButton.longPressOnClick = (Action<bool>)Delegate.Combine(uIButton.longPressOnClick, new Action<bool>(OnLongPressOnClick));
		}
	}

	public override void OnReleaseCell()
	{
		base.OnReleaseCell();
		btn_self.onClick.RemoveListener(OnClick);
		UIButton uIButton = btn_self;
		uIButton.longPressOnClick = (Action<bool>)Delegate.Remove(uIButton.longPressOnClick, new Action<bool>(OnLongPressOnClick));
	}

	public override void OnUpdateCell(IList dataList, int index)
	{
		base.OnUpdateCell(dataList, index);
		ChatEmojiCfg data = (dataList as List<ChatEmojiCfg>).get_Item(index);
		DrawView(data);
	}

	private void DrawView(ChatEmojiCfg data)
	{
		m_data = data;
		isAction = data.type == 8;
		bool flag = false;
		int num = data.displayIcon;
		if (!isAction)
		{
			ChatEmojiConfig chatEmojiConfig = PbConfigManager.GetTables().TbChatEmojiConfig.Get(m_data.key);
			if (chatEmojiConfig != null)
			{
				flag = chatEmojiConfig.IsGIF;
				num = chatEmojiConfig.Icon;
			}
		}
		if (num > 0)
		{
			UIUtils.SetImageAsync(num, monoData.imgIcon);
		}
		UIUtils.SetActive(monoData.goGif, flag);
		if (flag)
		{
			monoData.imgIcon.material = UIUtils.StaticGifMaterial;
		}
		else
		{
			monoData.imgIcon.material = null;
		}
	}

	private void OnClick()
	{
		if (isAction)
		{
			World world = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld();
			Entity entity = PawnUtil.LocalRoleEntity(world);
			if (entity != null)
			{
				AbilityUtils.TryTriggerEmotes(world, entity, m_data.key);
				GameStateComponent singletonComponent = CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld().GetSingletonComponent<GameStateComponent>();
				if (singletonComponent != null)
				{
					CSnap.Core.MonoSingleton<DataAnalyticsManager>.Instance.TAEvent_EmotesAni_Use(m_data.decorationId, inBattle: true, (int)singletonComponent.MapID, (int)singletonComponent.GameMode);
				}
			}
		}
		else if (m_data.key > 0)
		{
			Signals.Get<ChatSelectEmojiSignal>().Dispatch(m_data.decorationId);
		}
	}

	private void OnLongPressOnClick(bool obj)
	{
		if (m_data.key > 0 && Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() != 6)
		{
			Signals.Get<ChatLongPressEmojiSignal>().Dispatch(m_data.decorationId, transform as RectTransform);
		}
	}
}
