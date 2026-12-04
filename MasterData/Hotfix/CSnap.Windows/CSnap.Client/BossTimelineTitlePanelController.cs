using System.Collections.Generic;
using CSnap.Core;
using CSnap.UIFramework;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class BossTimelineTitlePanelController : APanelController
{
	private MonoBossTimelineTitlePanelController monoData;

	private float _timeToShowSkip;

	private float _leftTime;

	private bool _isUpdate;

	private int _lastShowSecond = -1;

	private Animation _backgroundAnimation;

	private string backgroundAnimClipPath = "Ani_BossTimelineTitlePanelController_Loop";

	protected override void OnInit()
	{
		base.OnInit();
		_backgroundAnimation = monoData.goBackGround.GetComponent<Animation>();
	}

	protected override void OnOpen()
	{
		monoData.btnSkip.onClick.AddListener(OnClickSkip);
		if (Data is BossTimelineTitlePanelData bossTimelineTitlePanelData)
		{
			monoData.txtBossName.SetTBText(bossTimelineTitlePanelData.BossNameLanguageID);
			monoData.txtBossDesc.SetTBText(bossTimelineTitlePanelData.BossDescLanguageID);
			_leftTime = bossTimelineTitlePanelData.TotalTime;
			if (_backgroundAnimation != null)
			{
				_backgroundAnimation.Play(backgroundAnimClipPath);
			}
			if (bossTimelineTitlePanelData.TimeToShowSkip > 0f)
			{
				_timeToShowSkip = bossTimelineTitlePanelData.TimeToShowSkip;
				monoData.goSkip.SetActive(value: false);
				_isUpdate = true;
				AddUpdate();
			}
			else
			{
				_timeToShowSkip = 0f;
				monoData.goSkip.SetActive(value: true);
			}
		}
	}

	protected override void OnClose()
	{
		monoData.btnSkip.onClick.RemoveAllListeners();
		_timeToShowSkip = 0f;
		if (_backgroundAnimation != null)
		{
			_backgroundAnimation.Stop();
		}
		if (_isUpdate)
		{
			RemoveUpdate();
			_isUpdate = false;
		}
		Entity entity = PawnUtil.LocalPlayerEntity(MonoSingleton<UIViewManager>.Instance.GetWorld());
		if (entity == null)
		{
			return;
		}
		PlayerOldBDDataRepComponent component = entity.GetComponent<PlayerOldBDDataRepComponent>();
		if (component.CurBossBdSelectableList.Count > 0)
		{
			List<int> list = CollectionPool<List<int>, int>.Get();
			list.Clear();
			list.AddRange(component.CurBossBdSelectableList);
			if (!MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("BossBDSelPanelController"))
			{
				MonoSingleton<UIViewManager>.Instance.OpenScreen("BossBDSelPanelController", new UIBossBDSelectViewData(list), null, isImmediate: true);
			}
		}
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void OnUpdate()
	{
		base.OnUpdate();
		if (_timeToShowSkip > 0f)
		{
			_timeToShowSkip -= Time.deltaTime;
			if (_timeToShowSkip <= 0f)
			{
				monoData.goSkip.SetActive(value: true);
			}
		}
		_leftTime -= Time.deltaTime;
		int num = Mathf.Max(0, Mathf.FloorToInt(_leftTime));
		if (_lastShowSecond != num)
		{
			_lastShowSecond = num;
			LocalizationManager.Instance.TryGetLanguage(780uL, out var value);
			LocalizationManager.Instance.TryGetLanguage(211uL, out var value2);
			monoData.txtClickToContinue.text = $"{value}({_lastShowSecond}{value2})";
		}
	}

	private void OnClickSkip()
	{
		MonoSingleton<UIViewManager>.Instance.GetWorld().GetService<TimeLineService>("TimeLineService").StopCurPlayingTimeLine();
		CloseRequest(this);
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBossTimelineTitlePanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
