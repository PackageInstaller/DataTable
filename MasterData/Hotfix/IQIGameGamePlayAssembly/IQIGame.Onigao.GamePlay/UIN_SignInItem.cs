using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_SignInItem : UIBaseNode
{
	protected class UIB_UIN_SignInItem
	{
		public ExImage image_BG { get; protected set; }

		public ExImage image_Icon { get; protected set; }

		public ExText text { get; protected set; }

		public GameObject signed { get; protected set; }

		public GameObject signInLate { get; protected set; }

		public GameObject image_Choose { get; protected set; }

		public GameObject blankPlaceholder { get; protected set; }

		public GameObject defaultNode { get; protected set; }

		public GameObject canSignIn { get; protected set; }

		public GameObject canNotSignIn { get; protected set; }

		public ExToggle slot_signIn_mould { get; protected set; }

		public ExText text_Date { get; protected set; }

		public GameObject tag_SoulBirth { get; protected set; }

		public GameObject tag_PlayerBirth { get; protected set; }

		public GameObject image_SignBefore { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("image_BG", out var value);
			image_BG = value;
			__binding.TryGetVariableValue<ExImage>("image_Icon", out var value2);
			image_Icon = value2;
			__binding.TryGetVariableValue<ExText>("text", out var value3);
			text = value3;
			__binding.TryGetVariableValue<GameObject>("signed", out var value4);
			signed = value4;
			__binding.TryGetVariableValue<GameObject>("signInLate", out var value5);
			signInLate = value5;
			__binding.TryGetVariableValue<GameObject>("image_Choose", out var value6);
			image_Choose = value6;
			__binding.TryGetVariableValue<GameObject>("blankPlaceholder", out var value7);
			blankPlaceholder = value7;
			__binding.TryGetVariableValue<GameObject>("defaultNode", out var value8);
			defaultNode = value8;
			__binding.TryGetVariableValue<GameObject>("canSignIn", out var value9);
			canSignIn = value9;
			__binding.TryGetVariableValue<GameObject>("canNotSignIn", out var value10);
			canNotSignIn = value10;
			__binding.TryGetVariableValue<ExToggle>("slot_signIn_mould", out var value11);
			slot_signIn_mould = value11;
			__binding.TryGetVariableValue<ExText>("text_Date", out var value12);
			text_Date = value12;
			__binding.TryGetVariableValue<GameObject>("tag_SoulBirth", out var value13);
			tag_SoulBirth = value13;
			__binding.TryGetVariableValue<GameObject>("tag_PlayerBirth", out var value14);
			tag_PlayerBirth = value14;
			__binding.TryGetVariableValue<GameObject>("image_SignBefore", out var value15);
			image_SignBefore = value15;
		}
	}

	private SignInDayData _signInData;

	private int _iconRefreshVersion;

	private Sprite _defaultBackgroundSprite;

	protected UIB_UIN_SignInItem ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_SignInItem();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_defaultBackgroundSprite = ui.image_BG.sprite;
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

	public void Show(SignInDayData signInData)
	{
		_signInData = signInData;
		RefreshUI();
		Show();
	}

	private void RefreshUI()
	{
		int refreshVersion = ++_iconRefreshVersion;
		bool flag = _signInData.IsEmptyStation();
		ui.defaultNode.SetActive(!flag);
		ui.blankPlaceholder.SetActive(flag);
		ui.slot_signIn_mould.interactable = !flag;
		ui.text_Date.text = (flag ? string.Empty : APIUIActivitySign.GetShowDay(_signInData.signInTime));
		ui.tag_SoulBirth.SetActive(!flag && _signInData.hasSoulBirthday);
		ui.tag_PlayerBirth.SetActive(!flag && _signInData.isPlayerBirthday);
		ui.signed.SetActive(value: false);
		ui.signInLate.SetActive(value: false);
		ui.canSignIn.SetActive(value: false);
		ui.canNotSignIn.SetActive(value: false);
		ui.image_Icon.SetActive(isActive: false);
		if (!flag)
		{
			bool flag2 = !string.IsNullOrEmpty(_signInData.cfgSignIn.BackGround);
			ui.image_BG.SetActive(isActive: true);
			if (flag2)
			{
				SetImageSprite(ui.image_BG, _signInData.cfgSignIn.BackGround_fullPath);
			}
			else
			{
				ResetBackground();
			}
			int key = _signInData.cfgSignIn.Reward.get_Item(0);
			int num = _signInData.cfgSignIn.Reward.get_Item(1);
			CfgItem cfg = TableCenter.item.Get(key);
			RefreshIcon(cfg, refreshVersion).Forget();
			ui.text.text = APIUIActivitySign.GetRewardNum(num);
			EnumSignInState signInState = _signInData.GetSignInState();
			ui.signed.SetActive(signInState == EnumSignInState.SignedIn);
			ui.signInLate.SetActive(signInState == EnumSignInState.CanRetroactivelySigned);
			ui.canSignIn.SetActive(signInState == EnumSignInState.CanSignIn);
			ui.canNotSignIn.SetActive(signInState == EnumSignInState.CanNotSignIn);
			bool flag3 = signInState == EnumSignInState.CanSignIn || _signInData.IsFuturedate();
			ui.image_SignBefore.SetActive(!flag3);
		}
		else
		{
			ResetBackground();
			ui.image_BG.SetActive(isActive: false);
			ui.text.text = string.Empty;
		}
	}

	private void ResetBackground()
	{
		SetImageSprite(ui.image_BG, null);
		ui.image_BG.sprite = _defaultBackgroundSprite;
	}

	private async UniTaskVoid RefreshIcon(CfgItem cfg, int refreshVersion)
	{
		await SetImageSpriteAsync(ui.image_Icon, cfg.IconBig_fullPath);
		if (refreshVersion == _iconRefreshVersion)
		{
			ui.image_Icon.SetActive(isActive: true);
		}
	}
}
