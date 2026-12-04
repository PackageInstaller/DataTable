using System;
using System.Collections.Generic;
using CfgTable;
using Coffee.UIExtensions;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GameAOT;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_LotteryResultCell : UIBaseNode
{
	protected class UIB_UIN_LotteryResultCell
	{
		public ExImage fragmentIcon { get; protected set; }

		public ExButton btnMain { get; protected set; }

		public RectTransform iconRoot { get; protected set; }

		public ExText textFragmentCount { get; protected set; }

		public RectTransform root { get; protected set; }

		public RectTransform newNode { get; protected set; }

		public ExImage iconQuality { get; protected set; }

		public ExImage bgQuality { get; protected set; }

		public ExImage heroElementType { get; protected set; }

		public ExImage heroClassType { get; protected set; }

		public ExImage equipClassType { get; protected set; }

		public UIParticle uiParticle { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("fragmentIcon", out var value);
			fragmentIcon = value;
			__binding.TryGetVariableValue<ExButton>("btnMain", out var value2);
			btnMain = value2;
			__binding.TryGetVariableValue<RectTransform>("iconRoot", out var value3);
			iconRoot = value3;
			__binding.TryGetVariableValue<ExText>("textFragmentCount", out var value4);
			textFragmentCount = value4;
			__binding.TryGetVariableValue<RectTransform>("root", out var value5);
			root = value5;
			__binding.TryGetVariableValue<RectTransform>("newNode", out var value6);
			newNode = value6;
			__binding.TryGetVariableValue<ExImage>("iconQuality", out var value7);
			iconQuality = value7;
			__binding.TryGetVariableValue<ExImage>("bgQuality", out var value8);
			bgQuality = value8;
			__binding.TryGetVariableValue<ExImage>("heroElementType", out var value9);
			heroElementType = value9;
			__binding.TryGetVariableValue<ExImage>("heroClassType", out var value10);
			heroClassType = value10;
			__binding.TryGetVariableValue<ExImage>("equipClassType", out var value11);
			equipClassType = value11;
			__binding.TryGetVariableValue<UIParticle>("uiParticle", out var value12);
			uiParticle = value12;
		}
	}

	private const int RootOffset = 60;

	private GameObject _curIconGo;

	private int _iconLoadVersion;

	private UIEffectEntityView _animEndEffect;

	private uint _animDelayTimer;

	protected UIB_UIN_LotteryResultCell ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_LotteryResultCell();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		ui.root.gameObject.SetActive(value: false);
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
		_iconLoadVersion++;
		if (_curIconGo != null)
		{
			UnityEngine.Object.Destroy(_curIconGo);
			_curIconGo = null;
		}
		CancelAnim();
		ui.root.gameObject.SetActive(value: false);
	}

	protected override void AddUGUIListener()
	{
		ui.btnMain.onClick.AddListener(OnClickBtnMain);
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		_iconLoadVersion++;
		if (_curIconGo != null)
		{
			UnityEngine.Object.Destroy(_curIconGo);
			_curIconGo = null;
		}
	}

	public void Show(LotteryCardPOD lotteryCardPOD, int index)
	{
		CfgLotteryCard cfgLotteryCard = TableCenter.lotteryCard.Get(lotteryCardPOD.cardId);
		int num = 0;
		IReadOnlyList<int> readOnlyList = null;
		int num2 = 0;
		bool flag = cfgLotteryCard.HeroId != 0;
		ui.heroClassType.transform.parent.gameObject.SetActive(flag);
		ui.equipClassType.gameObject.SetActive(!flag);
		if (flag)
		{
			CfgHero cfgHero = TableCenter.hero.Get(cfgLotteryCard.HeroId);
			TableCenter.skin.Get(cfgHero.DefaultSkin);
			num = 1;
			num2 = cfgHero.GetDefaultBigStar();
			readOnlyList = cfgHero.TransItem;
			SetImageSprite(ui.heroClassType, APIUIHeroInfo.GetHeroClassTypeIcon(cfgHero.HeroClass));
			SetImageSprite(ui.heroElementType, APIUIFormationPopup.GetHeroElementTypeIcon(cfgHero.HeroElementType));
		}
		else
		{
			CfgItem cfgItem = TableCenter.item.Get(cfgLotteryCard.ItemId);
			num = cfgLotteryCard.ItemNum;
			num2 = cfgItem.Quality;
			SetImageSprite(ui.equipClassType, APIUIEquip.GetEquipType(cfgItem.SubType));
		}
		SetImageSprite(ui.iconQuality, APIUILotteryRewardList.GetQualityIcon(num2, flag));
		SetImageSprite(ui.bgQuality, APIUILotteryRewardList.GetQualityBg(num2, flag));
		LoadMainIcon(cfgLotteryCard.CardPrefab_fullPath).Forget();
		SetCount(num);
		ui.fragmentIcon.transform.parent.gameObject.SetActive(lotteryCardPOD.fragmentization);
		if (lotteryCardPOD.fragmentization)
		{
			int key = readOnlyList.get_Item(0);
			int count = readOnlyList.get_Item(1);
			CfgItem cfgItem2 = TableCenter.item.Get(key);
			SetImageSprite(ui.fragmentIcon, cfgItem2.Icon_fullPath);
			ui.textFragmentCount.text = APIUILotteryRewardList.GetRewardCountText(count);
		}
		ui.newNode.gameObject.SetActive(lotteryCardPOD.isNew);
		Anim(index, flag, num2).Forget();
	}

	private async UniTaskVoid Anim(int index, bool isHero, int quality)
	{
		CancelAnim();
		Vector2 pos = ui.root.anchoredPosition;
		pos.y = 900f;
		ui.root.anchoredPosition = pos;
		float interval = (float)index * 0.08f;
		_animDelayTimer = ManagerCenter.Timer.StartOneTimer(interval);
		try
		{
			await _animDelayTimer.AwaitTimer();
			_animDelayTimer = 0u;
			ui.root.gameObject.SetActive(value: true);
			_animEndEffect = Singleton<UIEffectManager>.Instance.CreateEntity(APIUILotteryRewardList.GetQualityEffect(quality, isHero));
			UniTask<EntityLoadState> uniTask = _animEndEffect.Load();
			pos.y = (index + 1) % 2 * -60;
			UniTask tweenTask = DOTween.Sequence().SetLink(gameObject).SetTarget(ui.root)
				.Append(ui.root.DOAnchorPos(pos, 0.2f).SetEase(Ease.Linear))
				.Play()
				.ToUniTask();
			if (await uniTask == EntityLoadState.Error || _animEndEffect == null || _animEndEffect.gameObject == null)
			{
				return;
			}
			_animEndEffect.gameObject.SetActive(value: false);
			try
			{
				await tweenTask;
				if (_animEndEffect == null)
				{
					return;
				}
				_animEndEffect.gameObject.SetActive(value: true);
				ui.uiParticle.SetParticleSystemInstance(_animEndEffect.gameObject, destroyOldParticles: false);
				ui.uiParticle.Play();
			}
			catch (OperationCanceledException)
			{
			}
			catch (Exception e)
			{
				LogGame.LogException(e);
			}
		}
		catch (OperationCanceledException)
		{
		}
	}

	private void CancelAnim()
	{
		if (_animDelayTimer != 0)
		{
			_animDelayTimer.StopTimer();
			_animDelayTimer = 0u;
		}
		if (_animEndEffect != null)
		{
			if (_animEndEffect.gameObject != null)
			{
				_animEndEffect.gameObject.SetActive(value: true);
				_animEndEffect.gameObject.transform.parent = null;
				ui.uiParticle.RefreshParticles();
			}
			Singleton<UIEffectManager>.Instance.HideEntity(_animEndEffect);
			_animEndEffect = null;
		}
		ui.root.DOKill();
	}

	private async UniTaskVoid LoadMainIcon(string cardPrefabPath)
	{
		int loadVersion = ++_iconLoadVersion;
		if (_curIconGo != null)
		{
			UnityEngine.Object.Destroy(_curIconGo);
			_curIconGo = null;
		}
		GameObject gameObject = await resLoader.LoadABAssetAwait<GameObject>(cardPrefabPath);
		if (loadVersion == _iconLoadVersion && !isDisposed && !(gameObject == null))
		{
			_curIconGo = UnityExtension.Instantiate(gameObject, ui.iconRoot);
		}
	}

	private void SetCount(int count)
	{
	}

	private void OnClickBtnMain()
	{
	}
}
