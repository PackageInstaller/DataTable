using System.Linq;
using CSnap.Core;
using CSnap.UIFramework;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class AccountBtnItem : AUIItemView
{
	private MonoAccountBtnItem monoData;

	private uint _trialTimer;

	private DecorationConfig _tbDecoCfg;

	private TrialCardItem _trialCardData;

	[SerializeField]
	private ItemLabelItemView _labelItem;

	protected override void OnInit()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoAccountBtnItem>();
		}
	}

	public void AddListeners()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoAccountBtnItem>();
		}
		monoData.btnConfirm.onClick.AddListener(OnBtnConfirmClick);
		monoData.btnTrialConfirm.onClick.AddListener(OnBtnConfirmClick);
		monoData.btnGoGet.onClick.AddListener(OnBtnGoGetClick);
		monoData.btnGain.onClick.AddListener(OnBtnGainClick);
	}

	public void RemoveListeners()
	{
		DestroyTrialTimer();
		monoData.btnConfirm.onClick.RemoveListener(OnBtnConfirmClick);
		monoData.btnTrialConfirm.onClick.RemoveListener(OnBtnConfirmClick);
		monoData.btnGoGet.onClick.RemoveListener(OnBtnGoGetClick);
		monoData.btnGain.onClick.RemoveListener(OnBtnGainClick);
	}

	private void OnBtnConfirmClick()
	{
		if (_tbDecoCfg != null)
		{
			ModelFacade4All.GetModel<ModelPlayer>().On_CS_ApplyDecoration(_tbDecoCfg.Id);
		}
	}

	private void OnBtnGainClick()
	{
		GoToObtain(monoData.btnGain.gameObject);
	}

	private void OnBtnGoGetClick()
	{
		GoToObtain(monoData.btnGoGet.gameObject);
	}

	private void GoToObtain(GameObject btn)
	{
		if (_tbDecoCfg != null)
		{
			int[][] condition = _tbDecoCfg.Condition;
			if (condition != null && condition.Count() > 0 && condition[0].Count() > 1)
			{
				ModelFacade4All.GetModel<ModelItem>().GoToObtain(condition[0][1], 1L, btn.transform);
			}
		}
	}

	public void RefreshInfo(DecorationConfig tbDecoration)
	{
		_tbDecoCfg = tbDecoration;
		monoData.txtName.SetTBText(tbDecoration.Name);
		monoData.txtDesc.SetTBText(tbDecoration.Explain);
		UIUtils.SetImageQuality(monoData.imgQuality, tbDecoration.Quality);
		ResourceItem resourceItem = new ResourceItem(tbDecoration.Id, EResourceItemType.Decoration);
		if (_labelItem != null)
		{
			_labelItem.RefreshLabel(resourceItem.GetTag(), EItemLabelType.Complete);
		}
	}

	public void RefreshBtn(DecorationConfig tbDecoration, bool bIsUsing, TrialCardItem trialCardData)
	{
		DestroyTrialTimer();
		_trialCardData = trialCardData;
		UIUtils.SetActive(monoData.txtTips.gameObject, flag: false);
		UIUtils.SetActive(monoData.btnGray.gameObject, flag: false);
		_tbDecoCfg = tbDecoration;
		if (tbDecoration == null)
		{
			return;
		}
		ModelDecoration model = ModelFacade4All.GetModel<ModelDecoration>();
		ModelFacade4All.GetModel<ModelPlayer>();
		bool flag = model.IsOnwed(tbDecoration.Id);
		bool flag2 = trialCardData?.IsInTrial() ?? false;
		int itemId = ((tbDecoration.Condition.Length != 0 && tbDecoration.Condition[0].Length > 1) ? tbDecoration.Condition[0][1] : 0);
		bool flag3 = ModelFacade4All.GetModel<ModelItem>().HasNavigateId(itemId);
		UIUtils.SetActive(monoData.goUse, bIsUsing && !flag2);
		UIUtils.SetActive(monoData.btnConfirm.gameObject, flag && !flag2 && !bIsUsing && tbDecoration.Type != 8);
		UIUtils.SetActive(monoData.goTrial, flag2);
		UIUtils.SetActive(monoData.goGain, !flag & flag3);
		UIUtils.SetActive(monoData.goObtainDisable, !flag && !flag3);
		if (flag)
		{
			if (flag2)
			{
				UIUtils.SetActive(monoData.btnGoGet.gameObject, bIsUsing);
				UIUtils.SetActive(monoData.btnTrialConfirm.gameObject, !bIsUsing);
			}
		}
		else
		{
			int[][] condition = tbDecoration.Condition;
			bool flag4 = condition != null && condition.Count() > 0;
			UIUtils.SetActive(monoData.goGainHint, !flag4);
			UIUtils.SetActive(monoData.btnGain.gameObject, flag4);
		}
		UIUtils.SetActive(monoData.goTrialCard, flag2);
		if (flag2)
		{
			_trialTimer = MonoSingleton<TimerManager>.Instance.AddTimer(RefreshTrialTime, 0f, -1, 0.2f);
		}
	}

	private void RefreshTrialTime()
	{
		bool flag = _trialCardData != null && _trialCardData.IsInTrial();
		UIUtils.SetActive(monoData.goTrialCard, flag);
		if (flag)
		{
			monoData.txtExpiredTime.SetText(UIUtils.GetLanguageText(553) + _trialCardData.GetTrialTime());
		}
		else
		{
			DestroyTrialTimer();
		}
	}

	public void DestroyTrialTimer()
	{
		if (_trialTimer != 0)
		{
			MonoSingleton<TimerManager>.Instance.RemoveTimer(_trialTimer);
			_trialTimer = 0u;
		}
	}
}
