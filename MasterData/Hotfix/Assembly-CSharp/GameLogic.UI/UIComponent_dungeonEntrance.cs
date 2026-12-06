using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_dungeonEntrance : UIComponentBase
{
	private static readonly float LINE_TWEEN_DURATION = 0.3f;

	[Header("关卡类型")]
	public GameObject uiObj_story;

	public GameObject uiObj_battle;

	[Header("关卡连线")]
	public UI2DSprite uiSprite_line;

	[Header("关卡背景")]
	public UI2DSprite uiSprite_bgStory;

	public UI2DSprite uiSprite_bgBattle;

	[Header("关卡编号")]
	public UILabel uiLabel_numStory;

	public UILabel uiLabel_numBattle;

	[Header("锁定状态")]
	public UI2DSprite uiSprite_lock;

	public UI2DSprite uiSprite_maskStory;

	public UI2DSprite uiSprite_maskBattle;

	[Header("已完成状态")]
	public UI2DSprite uiSprite_finish;

	[Header("当前选中")]
	public GameObject uiObj_select;

	public DynamicEffectLayer deffect_layer;

	[Header("出现动效")]
	public Animation anim_show;

	public UIWidget uiWidget_content;

	[Header("BoxCollider")]
	public BoxCollider bc_click;

	[Header("HoldUp")]
	public GameObject uiObj_holdUp;

	public DynamicEffectLayer deffect_layerHoldUp;

	[Header("通关提示")]
	public GameObject uiObj_tips;

	public UILabel uiLabel_tips;

	private GameData_Dungeon _dungeon;

	private GameData_DungeonDrama _drama;

	private GameData_DungeonDramaActivity _actDrama;

	private int _eclipsePreLevelUnmet;

	private List<UI2DSprite> _listLine = new List<UI2DSprite>();

	public GameData_DungeonDrama Drama => _drama;

	public GameData_DungeonDramaActivity ActDrama => _actDrama;

	public bool Visible { get; private set; }

	public bool HoldUp { get; private set; }

	public override void Reset()
	{
		_dungeon = null;
		_drama = null;
		_actDrama = null;
		for (int i = 0; i < _listLine.Count; i++)
		{
			Object.Destroy(_listLine.get_Item(i).gameObject);
		}
		_listLine.Clear();
		uiSprite_line.alpha = 0f;
		uiWidget_content.alpha = 0f;
		uiWidget_content.transform.localScale = Vector3.zero;
		GLMisc.SetActive(uiObj_select, in_enable: false);
	}

	public override void DoClick()
	{
		if (_eclipsePreLevelUnmet > 0)
		{
			int num = Singleton<DungeonDataManager>.Get().GetEclipseDungeonDepthIndex(_eclipsePreLevelUnmet) * 10;
			string text = string.Format(Localization.Get("UI_Eclipse_PreLevelTip"), num);
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_FloatText });
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_UI_FloatText__SetContent>(new object[2]
			{
				Name_FloatText.LevelPre,
				text
			});
		}
		else
		{
			base.DoClick();
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_DungeonEntrancePop });
			Singleton<SignalManager>.Get().Find<Signal_Flush_Dungeon_InitPop>()?.Invoke(_dungeon);
		}
	}

	public void Init(GameData_Dungeon dungeonData, GameData_DungeonDrama dramaData, int chapter, int order, UIPanel panel)
	{
		if (dungeonData != null && dramaData != null)
		{
			deffect_layer.SetPanel(panel);
			deffect_layerHoldUp.SetPanel(panel);
			_dungeon = dungeonData;
			_drama = dramaData;
			RefreshInfo(dungeonData, chapter, order);
			RefreshPosition(dramaData);
			RefreshState();
			RefreshVisible();
			RefreshPassTips();
			RefreshHoldUp(isHoldUp: false);
		}
	}

	public void Init(GameData_Dungeon dungeonData, GameData_DungeonDramaActivity dramaData, int chapter, int order, UIPanel panel)
	{
		if (dungeonData != null && dramaData != null)
		{
			deffect_layer.SetPanel(panel);
			deffect_layerHoldUp.SetPanel(panel);
			_dungeon = dungeonData;
			_actDrama = dramaData;
			RefreshInfo(dungeonData, chapter, order);
			RefreshPosition(dramaData);
			RefreshState();
			RefreshVisible();
			RefreshPassTips();
			RefreshHoldUp(isHoldUp: false);
		}
	}

	public void RefreshSelect(bool select)
	{
		PlayShow(select);
	}

	public void RefreshVisible()
	{
		if (_drama != null)
		{
			Dictionary<int, DungeonHistory> dungeonHistory = Singleton<DungeonDataManager>.Get().DungeonHistory;
			string[] array = _drama.preLevel.Split('|');
			Visible = true;
			_eclipsePreLevelUnmet = 0;
			for (int i = 0; i < array.Length; i++)
			{
				int.TryParse(array[i], out var result);
				if (result > 0 && !dungeonHistory.ContainsKey(result))
				{
					GameData_Dungeon data = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(result);
					if (data == null || !data.IsEclipseDungeon)
					{
						Visible = false;
						break;
					}
					if (_eclipsePreLevelUnmet == 0)
					{
						_eclipsePreLevelUnmet = result;
					}
				}
			}
			GLMisc.SetActive(gameObject, Visible);
		}
		else
		{
			if (_actDrama == null)
			{
				return;
			}
			Dictionary<int, DungeonHistory> dungeonHistory2 = Singleton<DungeonDataManager>.Get().DungeonHistory;
			string[] array2 = _actDrama.preLevel.Split('|');
			Visible = true;
			_eclipsePreLevelUnmet = 0;
			for (int j = 0; j < array2.Length; j++)
			{
				int.TryParse(array2[j], out var result2);
				if (result2 > 0 && !dungeonHistory2.ContainsKey(result2))
				{
					GameData_Dungeon data2 = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(result2);
					if (data2 == null || !data2.IsEclipseDungeon)
					{
						Visible = false;
						break;
					}
					if (_eclipsePreLevelUnmet == 0)
					{
						_eclipsePreLevelUnmet = result2;
					}
				}
			}
			GLMisc.SetActive(gameObject, Visible);
		}
	}

	public void RefreshState()
	{
		int num = 0;
		if (_drama != null)
		{
			Dictionary<int, DungeonHistory> dungeonHistory = Singleton<DungeonDataManager>.Get().DungeonHistory;
			if (_drama.playerLevel <= Singleton<PlayerManager>.Get().Master.Level)
			{
				num = ((!dungeonHistory.ContainsKey(_drama.ID)) ? 1 : 2);
			}
		}
		else if (_actDrama != null)
		{
			Dictionary<int, DungeonHistory> dungeonHistory2 = Singleton<DungeonDataManager>.Get().DungeonHistory;
			if (_actDrama.playerLevel <= Singleton<PlayerManager>.Get().Master.Level)
			{
				num = ((!dungeonHistory2.ContainsKey(_actDrama.ID)) ? 1 : 2);
			}
		}
		switch (num)
		{
		case 0:
			GLMisc.SetActive(uiSprite_lock.gameObject, in_enable: true);
			GLMisc.SetActive(uiSprite_maskStory.gameObject, in_enable: true);
			GLMisc.SetActive(uiSprite_maskBattle.gameObject, in_enable: true);
			GLMisc.SetActive(uiSprite_finish.gameObject, in_enable: false);
			break;
		case 1:
			GLMisc.SetActive(uiSprite_lock.gameObject, in_enable: false);
			GLMisc.SetActive(uiSprite_maskStory.gameObject, in_enable: false);
			GLMisc.SetActive(uiSprite_maskBattle.gameObject, in_enable: false);
			GLMisc.SetActive(uiSprite_finish.gameObject, in_enable: false);
			break;
		default:
			GLMisc.SetActive(uiSprite_lock.gameObject, in_enable: false);
			GLMisc.SetActive(uiSprite_maskStory.gameObject, in_enable: false);
			GLMisc.SetActive(uiSprite_maskBattle.gameObject, in_enable: false);
			GLMisc.SetActive(uiSprite_finish.gameObject, in_enable: true);
			break;
		}
	}

	public void RefreshLine(Vector3 preNode)
	{
		UI2DSprite uI2DSprite = Object.Instantiate(uiSprite_line, gameObject.transform);
		_listLine.Add(uI2DSprite);
		Vector3 localPosition = gameObject.transform.localPosition;
		float num = Vector3.Distance(preNode, localPosition);
		uI2DSprite.width = (int)num;
		uI2DSprite.gameObject.transform.localEulerAngles = new Vector3(0f, 0f, Vector3.SignedAngle(preNode - localPosition, Vector3.right, -Vector3.forward));
		uI2DSprite.alpha = 1f;
		uI2DSprite.fillAmount = 0f;
	}

	public void RefreshHoldUp(bool isHoldUp)
	{
		HoldUp = isHoldUp;
		GLMisc.SetActive(uiObj_holdUp, HoldUp);
	}

	public void RefreshPassTips()
	{
		if (_dungeon != null && !string.IsNullOrEmpty(_dungeon.passTips) && !Singleton<DungeonDataManager>.Get().IsDungeonPassed(_dungeon.ID))
		{
			GLMisc.SetActive(uiObj_tips, in_enable: true);
			uiLabel_tips.text = _dungeon.passTips;
		}
		else
		{
			GLMisc.SetActive(uiObj_tips, in_enable: false);
			uiLabel_tips.text = string.Empty;
		}
	}

	public void Anim_PlayShowEnd()
	{
		bc_click.enabled = true;
		GLMisc.SetActive(uiObj_select, in_enable: true);
	}

	private void PlayShow(bool enabled)
	{
		if (enabled)
		{
			uiWidget_content.alpha = 0f;
			uiWidget_content.transform.localScale = Vector3.zero;
			bc_click.enabled = false;
			GLMisc.SetActive(uiObj_select, in_enable: false);
			if (_listLine != null && _listLine.Count > 0)
			{
				for (int i = 0; i < _listLine.Count; i++)
				{
					_listLine.get_Item(i).fillAmount = 0f;
					TweenFillAmount tweenFillAmount = UITweener.Begin<TweenFillAmount>(_listLine.get_Item(i).gameObject, LINE_TWEEN_DURATION);
					tweenFillAmount.from = 0f;
					tweenFillAmount.to = 1f;
				}
				GameTimer.Create(LINE_TWEEN_DURATION, null, () =>
				{
					anim_show?.Play();
				});
			}
			else
			{
				anim_show?.Play();
			}
			return;
		}
		if (_listLine != null && _listLine.Count > 0)
		{
			for (int num = 0; num < _listLine.Count; num++)
			{
				_listLine.get_Item(num).fillAmount = 1f;
			}
		}
		uiWidget_content.alpha = 1f;
		uiWidget_content.transform.localScale = Vector3.one;
		bc_click.enabled = true;
		GLMisc.SetActive(uiObj_select, in_enable: false);
	}

	private void RefreshInfo(GameData_Dungeon dungeonData, int chapter, int order)
	{
		string text = string.Empty;
		string[] array = dungeonData.name.Split('|');
		if (array.Length >= 2)
		{
			text = array[0];
		}
		if (dungeonData.subType == 3)
		{
			GLMisc.SetActive(uiObj_story, in_enable: true);
			GLMisc.SetActive(uiObj_battle, in_enable: false);
			uiSprite_bgStory.sprite2D = MonoSingleton<UIAtlasMgr>.Get().DungeonEntrance.GetSprite(dungeonData.mainLineIcon);
			uiLabel_numStory.text = text;
		}
		else
		{
			GLMisc.SetActive(uiObj_story, in_enable: false);
			GLMisc.SetActive(uiObj_battle, in_enable: true);
			uiSprite_bgBattle.sprite2D = MonoSingleton<UIAtlasMgr>.Get().DungeonEntrance.GetSprite(dungeonData.mainLineIcon);
			uiLabel_numBattle.text = text;
		}
	}

	private void RefreshPosition(GameData_DungeonDrama dramaData)
	{
		string[] array = dramaData.iconPosition.Split(';');
		if (array.Length >= 2)
		{
			int.TryParse(array[0], out var result);
			int.TryParse(array[1], out var result2);
			gameObject.transform.localPosition = new Vector3(result, result2, 0f);
		}
	}

	private void RefreshPosition(GameData_DungeonDramaActivity dramaData)
	{
		string[] array = dramaData.iconPosition.Split(';');
		if (array.Length >= 2)
		{
			int.TryParse(array[0], out var result);
			int.TryParse(array[1], out var result2);
			gameObject.transform.localPosition = new Vector3(result, result2, 0f);
		}
	}
}
