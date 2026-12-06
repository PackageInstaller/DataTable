using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic;
using GameLogic.Controller;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using GameLogic.UI;
using UnityEngine;

public class ActivationButton : MonoBehaviour
{
	private AcStage _state = AcStage.Lock;

	private Animation _anim;

	private int _score;

	private TaskPageType _taskPageType;

	private bool _invoking;

	private bool _initialized;

	private bool _initItem;

	public GameObject[] uiObj_itemActive = new GameObject[2];

	public GameObject[] uiObj_itemInactive = new GameObject[2];

	public UI2DSprite[] uiSprite_iconActive = new UI2DSprite[2];

	public UILabel[] uiLabel_countActive = new UILabel[2];

	public UI2DSprite[] uiSprite_iconInactive = new UI2DSprite[2];

	public UILabel[] uiLabel_countInactive = new UILabel[2];

	public string ANIMATION_CLIP_NORMAL = "UI_Task_Activition_NormalNode";

	public string ANIMATION_CLIP_APPEAR = "UI_Task_Activition_Appear";

	public string ANIMATION_CLIP_SUSTAIN = "UI_Task_Activition_sustain";

	public string ANIMATION_CLIP_DISAPPEAR = "UI_Task_Activition_disappear";

	public string ANIMATION_CLIP_LOCKNODE = "UI_Task_Activition_LockNode";

	public int Score => _score;

	public void Init()
	{
		if (!_initialized)
		{
			_anim = GetComponent<Animation>();
			_anim.wrapMode = WrapMode.Once;
			int.TryParse(name, out _score);
			_initialized = true;
		}
	}

	public void ChangeState(AcStage state, TaskPageType taskPageType)
	{
		Init();
		_taskPageType = taskPageType;
		if (!_initItem)
		{
			_initItem = true;
			List<VecInt2> list = GLMisc.ParseMultiVec2FromStr_noCache(DataMisc.GetTaskShowItems(Score, (_taskPageType == TaskPageType.TaskDay) ? 11 : 12));
			if (list.Count >= 2)
			{
				GLMisc.SetActive(uiObj_itemActive[0], in_enable: true);
				GLMisc.SetActive(uiObj_itemActive[1], in_enable: true);
				GLMisc.SetActive(uiObj_itemInactive[0], in_enable: true);
				GLMisc.SetActive(uiObj_itemInactive[1], in_enable: true);
				GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(list.get_Item(0).x);
				if (data != null)
				{
					uiSprite_iconActive[0].sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(data.icon);
					uiLabel_countActive[0].text = list.get_Item(0).y.ToString();
					uiSprite_iconInactive[0].sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(data.icon);
					uiLabel_countInactive[0].text = list.get_Item(0).y.ToString();
				}
				GameData_Item data2 = Singleton<DataHub>.Get().GetData<GameData_Item>(list.get_Item(1).x);
				if (data2 != null)
				{
					uiSprite_iconActive[1].sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(data2.icon);
					uiLabel_countActive[1].text = list.get_Item(1).y.ToString();
					uiSprite_iconInactive[1].sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(data2.icon);
					uiLabel_countInactive[1].text = list.get_Item(1).y.ToString();
				}
			}
			else if (list.Count >= 1)
			{
				GLMisc.SetActive(uiObj_itemActive[0], in_enable: true);
				GLMisc.SetActive(uiObj_itemActive[1], in_enable: false);
				GLMisc.SetActive(uiObj_itemInactive[0], in_enable: true);
				GLMisc.SetActive(uiObj_itemInactive[1], in_enable: false);
				GameData_Item data3 = Singleton<DataHub>.Get().GetData<GameData_Item>(list.get_Item(0).x);
				uiSprite_iconActive[0].sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(data3.icon);
				uiLabel_countActive[0].text = list.get_Item(0).y.ToString();
				uiSprite_iconInactive[0].sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(data3.icon);
				uiLabel_countInactive[0].text = list.get_Item(0).y.ToString();
			}
			else
			{
				GLMisc.SetActive(uiObj_itemActive[0], in_enable: false);
				GLMisc.SetActive(uiObj_itemActive[1], in_enable: false);
				GLMisc.SetActive(uiObj_itemInactive[0], in_enable: false);
				GLMisc.SetActive(uiObj_itemInactive[1], in_enable: false);
			}
		}
		switch (state)
		{
		case AcStage.Normal:
			_anim.Play(ANIMATION_CLIP_NORMAL);
			break;
		case AcStage.Select:
			_anim.Play(ANIMATION_CLIP_APPEAR);
			_anim.PlayQueued(ANIMATION_CLIP_SUSTAIN).wrapMode = WrapMode.Loop;
			break;
		case AcStage.Lock:
			if (_state == AcStage.Select)
			{
				_anim.Play(ANIMATION_CLIP_DISAPPEAR);
			}
			else
			{
				_anim.Play(ANIMATION_CLIP_LOCKNODE);
			}
			break;
		}
		_state = state;
	}

	private void OnClick()
	{
		if (_state != AcStage.Select)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_ItemDetail });
			string taskShowItems = DataMisc.GetTaskShowItems(Score, (_taskPageType == TaskPageType.TaskDay) ? 11 : 12);
			Singleton<SignalManager>.Get().Find<Signal_Flush_ShowMayGetItems>()?.Invoke(taskShowItems);
		}
		else if (!_invoking)
		{
			_invoking = true;
			ChangeState(AcStage.Lock, _taskPageType);
			MonoSingleton<UIMgr>.Get().RetainProhibit();
			Invoke("RP_GotAcReward", _anim.GetClip(ANIMATION_CLIP_DISAPPEAR).length + 0.5f);
		}
	}

	private void RP_GotAcReward()
	{
		MonoSingleton<UIMgr>.Get().ReleaseProhibit();
		MonoSingleton<UIControllerMgr>.Get().GetController<Ctrl_Task>().RP_GotAcReward(Score, _taskPageType);
		_invoking = false;
	}
}
