using System.Collections.Generic;
using UnityEngine;

public class PointerClickEffect : HotBehaviour
{
	private int _effectIndex;

	private const int MAX_COUNT = 3;

	private List<ParticleSystem> _effs = new List<ParticleSystem>();

	private Dictionary<int, RectTransform> _effsTS = new Dictionary<int, RectTransform>();

	private Canvas _canvas;

	public int ClickTimes;

	private bool isRecord;

	public void Awake()
	{
		_canvas = gameObject.GetComponentInParent<Canvas>();
	}

	public override void Update()
	{
		if (WMUtilPlatform.IsMobile && !WMUtilPlatform.IsEditor)
		{
			CheckTouch();
		}
		else
		{
			CheckPointer();
		}
	}

	private void CheckTouch()
	{
		for (int i = 0; i < Input.touchCount; i++)
		{
			Touch touch = Input.GetTouch(i);
			if (touch.phase == TouchPhase.Began)
			{
				if (isRecord)
				{
					ClickTimes++;
				}
				if (!BaseBattleScene.IsInBattle)
				{
					PlayEff(touch.position);
				}
				else if (GameAudioManger.Inst.canPlayClickSoundEffect)
				{
					GameAudioManger.Inst.PlayBattleSoundEffect(BattleSoundEffectType.Click);
				}
			}
		}
	}

	private void CheckPointer()
	{
		if (Input.GetMouseButtonDown(0))
		{
			if (isRecord)
			{
				ClickTimes++;
			}
			if (!BaseBattleScene.IsInBattle && BattleEditScene.inst == null)
			{
				PlayEff(Input.mousePosition);
			}
			else if (GameAudioManger.Inst.canPlayClickSoundEffect)
			{
				GameAudioManger.Inst.PlayBattleSoundEffect(BattleSoundEffectType.Click);
			}
		}
	}

	private void PlayEff(Vector2 tapPos)
	{
		RectTransform ts = null;
		ParticleSystem clickEff = GetClickEff(out ts);
		if (StoryManager.Inst.storyDialogCtrl != null && StoryManager.Inst.storyDialogCtrl.isActive)
		{
			ts.SetParent(StoryManager.Inst.storyDialogCtrl.storyCanvas.transform);
		}
		else
		{
			ts.SetParent(transform);
		}
		ts.localScale = Vector3.one;
		if (_canvas.renderMode == RenderMode.ScreenSpaceOverlay)
		{
			ts.position = tapPos;
		}
		else
		{
			RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)transform, tapPos, UIRootCtrl.inst.uiCamera, out var localPoint);
			ts.anchoredPosition3D = localPoint;
		}
		ts.SetAsLastSibling();
		clickEff.Play();
	}

	private ParticleSystem GetClickEff(out RectTransform ts)
	{
		ParticleSystem particleSystem = null;
		if (_effs.Count == 3)
		{
			particleSystem = _effs.get_Item(_effectIndex);
			if (particleSystem == null)
			{
				particleSystem = CreateOneEff();
				_effs.set_Item(_effectIndex, particleSystem);
			}
		}
		else
		{
			particleSystem = CreateOneEff();
			_effs.Add(particleSystem);
		}
		ts = _effsTS.get_Item(_effectIndex);
		_effectIndex++;
		_effectIndex %= 3;
		return particleSystem;
	}

	private ParticleSystem CreateOneEff()
	{
		ParticleSystem component = Common.AddChild(transform, "Effect/UIEffect/dianji").GetComponent<ParticleSystem>();
		_effsTS.set_Item(_effectIndex, component.GetComponent<RectTransform>());
		return component;
	}

	public void RecycleAll()
	{
		for (int i = 0; i < _effs.Count; i++)
		{
			ParticleSystem particleSystem = _effs.get_Item(i);
			if (!(particleSystem == null))
			{
				particleSystem.transform.position = Define.HIDE_POS;
			}
		}
	}

	public void StartRecordTimes()
	{
		ClickTimes = 0;
		isRecord = true;
		Debug.Log("开始计数");
	}

	public int EndRecordTimes()
	{
		isRecord = false;
		Debug.Log("结束计数" + ClickTimes);
		return ClickTimes;
	}
}
