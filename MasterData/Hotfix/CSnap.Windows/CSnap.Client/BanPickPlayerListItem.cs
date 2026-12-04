using CSnap.Core;
using Model;
using UnityEngine;
using UnityEngine.UI;
using cfg.client;
using cfg.common;

namespace CSnap.Client;

public class BanPickPlayerListItem : MonoBehaviour
{
	private MonoBanPickPlayerListItem monoData;

	private Animation _animation;

	private uint _selectAnimTimerId;

	private const float AnimDuration = 1f;

	private float _timerEndTime;

	private uint _currentUid;

	private uint _chatTimerId;

	private const float ChatBubbleDuration = 5f;

	private Image _selectEffectImg;

	public static readonly Color SelfEffectColor = new Color(147f / 255f, 245f / 255f, 30f / 255f);

	public static readonly Color AllyEffectColor = new Color(0f, 1f, 218f / 255f);

	public static readonly Color OpponentEffectColor = Color.clear;

	public static readonly Color DefaultEffectColor = Color.clear;

	private void Awake()
	{
		_animation = GetComponentInChildren<Animation>();
	}

	private void OnEnable()
	{
		Signals.Get<OnGMEPlayerAudioStatusChanged>().AddListener(OnGMEAudioStateChanged);
	}

	private void OnDisable()
	{
		Signals.Get<OnGMEPlayerAudioStatusChanged>().RemoveListener(OnGMEAudioStateChanged);
		if (_selectAnimTimerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_selectAnimTimerId);
			_selectAnimTimerId = 0u;
		}
		if (_chatTimerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_chatTimerId);
			_chatTimerId = 0u;
		}
	}

	public void UpdateCell(bool isAlly, int index)
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBanPickPlayerListItem>();
			if (monoData.goFXSelectLight != null)
			{
				_selectEffectImg = monoData.goFXSelectLight.GetComponent<Image>();
			}
		}
		ModelBanPick model = ModelFacade4Lobby.GetModel<ModelBanPick>();
		uint roleId = ModelFacade4All.GetModel<ModelPlayer>().RoleId;
		ModelBanPick.TempBanPickPlayerData tempBanPickPlayerData = (isAlly ? model.GetAllyPlayerData(index) : null);
		bool flag = tempBanPickPlayerData != null && tempBanPickPlayerData.PlayerInfo.UserId == roleId;
		_currentUid = tempBanPickPlayerData?.PlayerInfo.UserId ?? 0;
		ModelGME model2 = ModelFacade4All.GetModel<ModelGME>();
		UIUtils.SetActive(monoData.goVoice, model2.GetRoomMemberSpeaking(_currentUid));
		RoleBaseConfig roleBaseConfig = null;
		if (tempBanPickPlayerData != null && tempBanPickPlayerData.RoleSelection != 0 && tempBanPickPlayerData.Locked)
		{
			roleBaseConfig = PbConfigManager.GetTables().TbRoleBase.Get(tempBanPickPlayerData.RoleSelection);
		}
		if (tempBanPickPlayerData != null)
		{
			monoData.txtName.SetText(UIUtils.ClientDisplayUserName(tempBanPickPlayerData.PlayerInfo.UserName));
			monoData.txtName.color = (flag ? ModelBanPick.SelfColor : ModelBanPick.DefaultColor);
		}
		else
		{
			monoData.txtName.SetText(2315uL, index + 1);
			monoData.txtName.color = ModelBanPick.DefaultColor;
		}
		if (roleBaseConfig != null)
		{
			RoleAvatarConfig roleAvatarConfig = PbConfigManager.GetTables().TbRoleAvatar.Get(roleBaseConfig.AvatarId);
			monoData.txtDes.SetTBText(roleBaseConfig.Name);
			UIUtils.SetActive(monoData.imgRole.gameObject, flag: true);
			UIUtils.SetImageAsync(roleAvatarConfig.SIcon, monoData.imgRole);
			UIUtils.SetImageAsync(roleAvatarConfig.SIcon, monoData.imgRoleBg);
			UIUtils.SetActive(monoData.goSelectingEffect, flag: false);
			UIUtils.SetActive(monoData.goBg, flag: false);
			UIUtils.SetActive(monoData.goFXSelectLight, flag: false);
			monoData.imgQualityFrm.color = DefaultEffectColor;
			return;
		}
		if (isAlly)
		{
			monoData.txtDes.SetText(2318uL);
		}
		else
		{
			monoData.txtDes.SetText("");
		}
		UIUtils.SetActive(monoData.imgRole.gameObject, flag: false);
		UIUtils.SetActive(monoData.goSelectingEffect, flag);
		UIUtils.SetActive(monoData.goBg, !flag & isAlly);
		UIUtils.SetActive(monoData.goFXSelectLight, flag: true);
		if (_selectEffectImg != null)
		{
			_selectEffectImg.color = (flag ? SelfEffectColor : AllyEffectColor);
		}
		Image imgQualityFrm = monoData.imgQualityFrm;
		Color color;
		if (flag)
		{
			color = SelfEffectColor;
		}
		else
		{
			color = (isAlly ? AllyEffectColor : OpponentEffectColor);
		}
		imgQualityFrm.color = color;
	}

	public void PrepareInitAnim(bool isAlly)
	{
		if (!(_animation == null))
		{
			string animation = (isAlly ? "Ani_BanPickPlayerBlueTeamItem_In" : "Ani_BanPickPlayerRedTeamItem_In");
			_animation.Play(animation);
			_animation.Sample();
			_animation.Stop();
		}
	}

	public void PlayInitAnim(bool isAlly)
	{
		if (!(_animation == null))
		{
			string animation = (isAlly ? "Ani_BanPickPlayerBlueTeamItem_In" : "Ani_BanPickPlayerRedTeamItem_In");
			_animation.Play(animation);
			_animation.Sample();
		}
	}

	public void PlaySelectedAnim()
	{
		if (!(_animation == null))
		{
			_animation.Play("Ani_BanPickPlayerBlueTeamItem_Lock");
			_animation.Sample();
		}
	}

	public void PlaySelectingAnim()
	{
		if (!(_animation == null))
		{
			_animation.Play("Ani_BanPickPlayerBlueTeamItem_Unlock");
			_animation.Sample();
		}
	}

	public void PlayChatAnim(short msgType, int cfgIdId, string content)
	{
		if (_chatTimerId != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_chatTimerId);
		}
		_chatTimerId = MonoSingleton<TimerManager>.Instance.AddTimer(OnPlayChatAnimCompleted, 5f);
		UIUtils.SetActive(monoData.goBanPickMainChatItem, flag: true);
		UpdateChatMsg(msgType, cfgIdId, content);
	}

	private void OnPlayChatAnimCompleted()
	{
		MonoSingleton<TimerManager>.Instance.RemoveTimer(_chatTimerId);
		UIUtils.SetActive(monoData.goBanPickMainChatItem, flag: false);
		_chatTimerId = 0u;
	}

	private void OnGMEAudioStateChanged(bool open, uint playerUid)
	{
		if (playerUid == _currentUid)
		{
			UIUtils.SetActive(monoData.goVoice, open);
		}
	}

	private void UpdateChatMsg(short msgType, int cfgId, string content)
	{
		bool flag = false;
		int cfgId2 = 0;
		bool flag2 = false;
		ulong num = 0uL;
		string text = "";
		switch (msgType)
		{
		case 1:
			text = content;
			break;
		case 2:
			if (cfgId > 0)
			{
				DecorationConfig decorationConfig = PbConfigManager.GetTables().TbDecoration.Get(cfgId);
				if (decorationConfig != null)
				{
					ChatEmojiConfig chatEmojiConfig = PbConfigManager.GetTables().TbChatEmojiConfig.Get(decorationConfig.RelevanceId);
					if (chatEmojiConfig != null)
					{
						if (chatEmojiConfig.Icon > 0)
						{
							flag = true;
							cfgId2 = chatEmojiConfig.Icon;
							flag2 = chatEmojiConfig.IsGIF;
						}
						else if (chatEmojiConfig.IconName > 0)
						{
							num = (ulong)chatEmojiConfig.IconName.Value;
						}
					}
				}
			}
			if (!flag && num == 0L)
			{
				num = 12149uL;
			}
			break;
		case 4:
		{
			ChatQuickMsgConfig chatQuickMsgConfig = PbConfigManager.GetTables().TbChatQuickMsgConfig.Get(cfgId);
			if (chatQuickMsgConfig != null && chatQuickMsgConfig.Content.HasValue)
			{
				LocalizationManager.Instance.TryGetLanguage((ulong)chatQuickMsgConfig.Content.Value, out var value);
				text = value;
			}
			break;
		}
		}
		UIUtils.SetActive(monoData.txtChatContent.gameObject, !flag);
		UIUtils.SetActive(monoData.imgEmoji.gameObject, flag);
		if (flag && monoData.imgEmoji != null)
		{
			if (UIUtils.SetImage(cfgId2, monoData.imgEmoji))
			{
				monoData.imgEmoji.material = (flag2 ? UIUtils.GifMaterial : null);
			}
		}
		else if (num != 0)
		{
			monoData.txtChatContent.SetText(num);
		}
		else if (!string.IsNullOrEmpty(text))
		{
			monoData.txtChatContent.SetText(text);
		}
	}
}
