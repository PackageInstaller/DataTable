using System;
using CSnap.Math;
using CSnap.UIFramework;
using UnityEngine;
using UnityEngine.UI;
using cfg.client;
using cfg.common;

namespace CSnap.Client;

public class TeamChatBubbleItem : AUIItemView
{
	private const int BaseChatMsgWeight = 36;

	private const int BaseChatMsgHeight = 36;

	private const int EmojiSize = 128;

	[SerializeField]
	private float LifeTime = 3f;

	[SerializeField]
	private int MaxChatMsgWeight = 500;

	[SerializeField]
	private UITextMeshPro txt_desc;

	[SerializeField]
	private Image img_emoji;

	private uint uid;

	private float endTime;

	private bool isUpdate;

	public Action<uint> OnTimerOver;

	protected override void OnUpdate()
	{
		if (Time.unscaledTime > endTime)
		{
			isUpdate = false;
			RemoveUpdate();
			OnTimerOver?.Invoke(uid);
		}
	}

	protected override void OnOpen()
	{
		base.OnOpen();
		if (isUpdate)
		{
			if (Time.unscaledTime > endTime)
			{
				isUpdate = false;
				OnTimerOver?.Invoke(uid);
			}
			else
			{
				AddUpdate(15);
			}
		}
	}

	protected override void OnClose()
	{
		base.OnClose();
		RemoveUpdate();
	}

	public void SetData(uint uid, short msgType, int cfgId, string content, float maxWidth = float.PositiveInfinity)
	{
		this.uid = uid;
		endTime = Time.unscaledTime + LifeTime;
		switch (msgType)
		{
		case 1:
			txt_desc.SetText(content);
			SetImgShowOrHide(isShow: false);
			CalcuRect(maxWidth);
			break;
		case 2:
			SetEmoji(cfgId, maxWidth);
			break;
		case 4:
		{
			ChatQuickMsgConfig chatQuickMsgConfig = PbConfigManager.GetTables().TbChatQuickMsgConfig.Get(cfgId);
			if (chatQuickMsgConfig.Content.HasValue)
			{
				LocalizationManager.Instance.TryGetLanguage((ulong)chatQuickMsgConfig.Content.Value, out var value);
				txt_desc.SetText(value);
				SetImgShowOrHide(isShow: false);
				CalcuRect(maxWidth);
			}
			break;
		}
		}
		if (!isUpdate)
		{
			isUpdate = true;
			AddUpdate(15);
		}
	}

	private void SetEmoji(int cfgId, float maxWidth)
	{
		if (cfgId <= 0)
		{
			return;
		}
		bool flag = false;
		ulong text = 12149uL;
		DecorationConfig decorationConfig = PbConfigManager.GetTables().TbDecoration.Get(cfgId);
		if (decorationConfig != null)
		{
			ChatEmojiConfig chatEmojiConfig = PbConfigManager.GetTables().TbChatEmojiConfig.Get(decorationConfig.RelevanceId);
			if (chatEmojiConfig != null)
			{
				if (SetImg(chatEmojiConfig.Icon, chatEmojiConfig.IsGIF))
				{
					SetImgShowOrHide(isShow: true);
					CalcuRect(MaxChatMsgWeight, isEmoji: true);
					flag = true;
				}
				else if (chatEmojiConfig.IconName.HasValue && chatEmojiConfig.IconName > 0)
				{
					text = (ulong)chatEmojiConfig.IconName.Value;
				}
			}
		}
		if (!flag)
		{
			txt_desc.SetText(text);
			SetImgShowOrHide(isShow: false);
			CalcuRect(maxWidth);
		}
	}

	private bool SetImg(int id, bool isGif)
	{
		if (img_emoji != null && UIUtils.SetImage(id, img_emoji))
		{
			SetImgShowOrHide(isShow: true);
			if (isGif)
			{
				img_emoji.material = UIUtils.GifMaterial;
			}
			else
			{
				img_emoji.material = null;
			}
			return true;
		}
		SetImgShowOrHide(isShow: false);
		return false;
	}

	private void SetImgShowOrHide(bool isShow)
	{
		if (isShow)
		{
			txt_desc.transform.localScale = Vector3.zero;
			img_emoji.transform.localScale = Vector3.one;
		}
		else
		{
			txt_desc.transform.localScale = Vector3.one;
			img_emoji.transform.localScale = Vector3.zero;
		}
	}

	private Vector2 CalcuRect(float maxWidth, bool isEmoji = false)
	{
		maxWidth = math.min(maxWidth, MaxChatMsgWeight);
		Vector2 vector = new Vector2(36f, 36f);
		if (isEmoji)
		{
			vector.x += 128f;
			vector.y += 128f;
		}
		else
		{
			Vector2 vector2 = new Vector2(maxWidth - 36f, float.PositiveInfinity);
			Vector2 preferredValues = txt_desc.GetPreferredValues(txt_desc.text, vector2.x, vector2.y);
			vector += preferredValues;
			if (vector.x > maxWidth)
			{
				vector.x = maxWidth;
			}
		}
		(transform as RectTransform).sizeDelta = vector;
		return vector;
	}
}
