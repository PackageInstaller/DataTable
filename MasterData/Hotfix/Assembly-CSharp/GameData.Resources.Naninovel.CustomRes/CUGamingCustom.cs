using System;
using System.Collections.Generic;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Framework.Helper;
using Framework.Resource;
using Framework.Signal;
using GameLogic;
using GameLogic.Data;
using GameLogic.Helper;
using GameLogic.UI;
using Naninovel;
using Naninovel.UI;
using UnityEngine;
using UnityEngine.UI;

namespace GameData.Resources.Naninovel.CustomRes;

public class CUGamingCustom : MonoBehaviour
{
	private static int _MAX_CLUES_NUM = 8;

	private static int _MAX_TRUE_CLUES_NUM = 5;

	private static readonly string _PATH_PIP_BG = "Naninovel/Backgrounds/";

	[Header("背景图片")]
	public RawImage uiRawImage_Bg;

	[Header("线索数组")]
	public Button[] arrBtn_Clues = new Button[_MAX_CLUES_NUM];

	[Header("进度组")]
	public Image[] arrImage_Prog = new Image[_MAX_TRUE_CLUES_NUM];

	public Image[] arrImage_ProgBg = new Image[_MAX_TRUE_CLUES_NUM];

	public Text uiText_Prog;

	[Header("全局遮挡")]
	public GameObject uiObj_mask;

	[Header("动效")]
	public CUGamingTween CuGamingTween;

	[Header("透明度组")]
	public CanvasGroup uiCanvas_content;

	[Header("镜头动效")]
	public RectTransform uiRect_camera;

	public RectTransform uiRect_middle;

	public RectTransform[] arrRect_edges = new RectTransform[4];

	public CanvasGroup uiCanvas_camera;

	[Header("小游戏进入退出展示")]
	public GameObject uiObj_startIcon;

	public GameObject uiObj_endIcon;

	[Header("调查弹窗")]
	public GameObject uiObj_clipView;

	private int _nowClueCount;

	private int _maxClueCount;

	private int _gameIndex = 1;

	private DialogueStage _dialogueStage;

	private GameData_ScenarioGame _scenarioGame;

	private bool _useHelp;

	private int _helpedIndex;

	private bool _clickClue;

	private bool _clickIgnore;

	private Vector2 edgePosi = new Vector2(100f, 50f);

	private Vector2[] edges = new Vector2[4]
	{
		new Vector2(1f, 1f),
		new Vector2(-1f, 1f),
		new Vector2(-1f, -1f),
		new Vector2(1f, -1f)
	};

	private void Awake()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_Play__CompleteQuickDialog>(CallBack_CompleteQD);
		Singleton<SignalManager>.Get().Subscribe<Signal_Play__EnterCUGaming>(CallBack_SetGameIndex);
	}

	private void OnDestroy()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Play__CompleteQuickDialog>(CallBack_CompleteQD);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Play__EnterCUGaming>(CallBack_SetGameIndex);
	}

	private void Update()
	{
		if (!Input.GetMouseButtonUp(0))
		{
			return;
		}
		if (_clickIgnore)
		{
			_clickIgnore = false;
			return;
		}
		Vector2 vector = Input.mousePosition;
		uiRect_camera.anchoredPosition = new Vector2(vector.x - (float)Screen.width / 2f, vector.y - (float)Screen.height / 2f);
		if (_clickClue)
		{
			PlayCameraTween(clickClue: true);
			_clickClue = false;
		}
		else
		{
			PlayCameraTween();
		}
	}

	public void Init_ReadData()
	{
		GLMisc.SetActive(uiObj_startIcon, in_enable: true);
		GLMisc.SetActive(uiObj_endIcon, in_enable: false);
		uiCanvas_content.alpha = 0f;
		GLMisc.SetActive(CuGamingTween, in_enable: true);
		CuGamingTween.CB_DoTween();
		RefreshInit();
		List<GameData_ScenarioGame> gameDatas = DataMisc.GetScenarioGamesByGameIndex(_gameIndex);
		_scenarioGame = gameDatas.get_Item(0);
		for (int i = 0; i < gameDatas.Count; i++)
		{
			if (gameDatas.get_Item(i).clueFake == 1)
			{
				_maxClueCount++;
			}
		}
		uiText_Prog.text = "已找到线索：" + _nowClueCount + "/" + _maxClueCount;
		for (int j = 0; j < _maxClueCount; j++)
		{
			GLMisc.SetActive(arrImage_ProgBg[j], in_enable: true);
		}
		for (int k = 0; k < arrBtn_Clues.Length; k++)
		{
			if (k >= gameDatas.Count)
			{
				GLMisc.SetActive(arrBtn_Clues[k], in_enable: false);
				continue;
			}
			Button button = arrBtn_Clues[k];
			if (!(button == null))
			{
				int i2 = k;
				button.onClick.AddListener(() =>
				{
					ClickClue(gameDatas.get_Item(i2), i2);
				});
				RawImage component = button.GetComponent<RawImage>();
				component.texture = Singleton<AssetsManager>.Get().Load<Texture>(_PATH_PIP_BG + "Game/" + gameDatas.get_Item(k).clueIcon);
				component.SetNativeSize();
				string[] array = gameDatas.get_Item(k).cluePosition.Split(';');
				component.rectTransform.anchoredPosition = ((array.Length > 1) ? new Vector2(Convert.ToInt32(array[0]), Convert.ToInt32(array[1])) : Vector2.zero);
			}
		}
		string tex = _PATH_PIP_BG + "Game/" + gameDatas.get_Item(0).bgTexture;
		SetTex(tex);
		Invoke("Delay_mid_init", 1f);
		Invoke("Delay_init", 2f);
	}

	private void Delay_mid_init()
	{
		uiCanvas_content.alpha = 1f;
	}

	private void Delay_init()
	{
		GLMisc.SetActive(CuGamingTween, in_enable: false);
		ShowQuickDialogue(_scenarioGame.startDialogue);
	}

	private void CallBack_SetGameIndex(int index)
	{
		_gameIndex = index;
	}

	private void CallBack_CompleteQD()
	{
		if (_dialogueStage == DialogueStage.Start)
		{
			_dialogueStage = DialogueStage.Processing;
			GLMisc.SetActive(uiObj_mask, in_enable: false);
		}
		else if (_dialogueStage == DialogueStage.FinalDialogue)
		{
			GLMisc.SetActive(uiObj_mask, in_enable: true);
			ShowQuickDialogue(_scenarioGame.endDialogue);
			_dialogueStage = DialogueStage.End;
		}
		else if (_dialogueStage == DialogueStage.End)
		{
			Do_end();
		}
	}

	private void Do_end()
	{
		GLMisc.SetActive(uiObj_startIcon, in_enable: false);
		GLMisc.SetActive(uiObj_endIcon, in_enable: true);
		GLMisc.SetActive(CuGamingTween, in_enable: true);
		CuGamingTween.CB_DoTween();
		uiCanvas_content.alpha = 1f;
		Invoke("Delay_mid_exit", 1f);
		Invoke("Delay_exit", 2f);
	}

	private void Delay_mid_exit()
	{
		uiCanvas_content.alpha = 0f;
	}

	private void Delay_exit()
	{
		GetComponent<CUGamingPanel>().Hide();
		Engine.GetService<IScriptPlayer>().SetWaitingForInputEnabled(enabled: false);
	}

	public void Release_Resource()
	{
		for (int i = 0; i < arrBtn_Clues.Length; i++)
		{
			Button button = arrBtn_Clues[i];
			if (!(button == null))
			{
				button.onClick.RemoveAllListeners();
			}
		}
	}

	public void CB_SkipYes()
	{
		Do_end();
		GLMisc.SetActive(uiObj_clipView, in_enable: false);
	}

	public void CB_SkipNo()
	{
		uiObj_clipView.GetComponent<DEffect_TipShow>()?.FinishDone(() =>
		{
			GLMisc.SetActive(uiObj_clipView, in_enable: false);
		});
	}

	public void CB_Skip()
	{
		_clickIgnore = true;
		GLMisc.SetActive(uiObj_clipView, in_enable: true);
	}

	public void CB_AskForHelp()
	{
		if (_nowClueCount == _maxClueCount)
		{
			return;
		}
		int helpedIndex = 0;
		RawImage changeBtn = null;
		for (int i = 0; i < arrBtn_Clues.Length; i++)
		{
			Button button = arrBtn_Clues[i];
			if (button.IsActive())
			{
				changeBtn = button.GetComponent<RawImage>();
				helpedIndex = i;
				break;
			}
		}
		if (changeBtn == null)
		{
			return;
		}
		_useHelp = true;
		_helpedIndex = helpedIndex;
		DOTween.To(() => changeBtn.color, (Color a) =>
		{
			changeBtn.color = a;
		}, Color.black, 0.3f).OnComplete(() =>
		{
			DOTween.To(() => changeBtn.color, (Color a) =>
			{
				changeBtn.color = a;
			}, Color.white, 0.3f);
		});
	}

	private void SetTex(string path)
	{
		Texture texture = Singleton<AssetsManager>.Get().Load<Texture>(path);
		uiRawImage_Bg.texture = texture;
	}

	private void ShowQuickDialogue(int index)
	{
		Singleton<SignalManager>.Get().Find<Signal_Play__PlayQuickDialog>()?.Invoke(index, DialogType.NaniUI);
	}

	private void ClickClue(GameData_ScenarioGame scenarioGame, int index)
	{
		_clickClue = true;
		RawImage clueImage = arrBtn_Clues[index].GetComponent<RawImage>();
		arrBtn_Clues[index].enabled = false;
		DOTween.To(() => clueImage.color, (Color a) =>
		{
			clueImage.color = a;
		}, Color.white, 0.5f);
		if (_useHelp && _helpedIndex == index)
		{
			_useHelp = false;
			ShowQuickDialogue(scenarioGame.clueAfter);
		}
		else
		{
			ShowQuickDialogue(scenarioGame.clueBefore);
		}
		if (scenarioGame.clueFake == 1)
		{
			GLMisc.SetActive(arrImage_Prog[_nowClueCount], in_enable: true);
			_nowClueCount++;
		}
		uiText_Prog.text = "已找到线索：" + _nowClueCount + "/" + _maxClueCount;
		if (_nowClueCount == _maxClueCount)
		{
			_dialogueStage = DialogueStage.FinalDialogue;
		}
	}

	private void RefreshInit()
	{
		GLMisc.SetActive(uiObj_clipView, in_enable: false);
		GLMisc.SetActive(uiObj_mask, in_enable: true);
		_dialogueStage = DialogueStage.Start;
		_maxClueCount = (_nowClueCount = 0);
		_clickClue = false;
		for (int i = 0; i < arrBtn_Clues.Length; i++)
		{
			GLMisc.SetActive(arrBtn_Clues[i], in_enable: true);
			arrBtn_Clues[i].enabled = true;
			arrBtn_Clues[i].GetComponent<RawImage>().color = Color.clear;
		}
		for (int j = 0; j < arrImage_Prog.Length; j++)
		{
			GLMisc.SetActive(arrImage_Prog[j], in_enable: false);
			GLMisc.SetActive(arrImage_ProgBg[j], in_enable: false);
		}
	}

	private void PlayCameraTween(bool clickClue = false)
	{
		uiCanvas_camera.alpha = 1f;
		if (!clickClue)
		{
			for (int i = 0; i < arrRect_edges.Length; i++)
			{
				int i2 = i;
				Vector3 targetPosi = edgePosi * edges[i];
				DOTween.To(() => arrRect_edges[i2].localPosition, (Vector3 a) =>
				{
					arrRect_edges[i2].localPosition = a;
				}, 0.8f * targetPosi, 0.5f).OnComplete(() =>
				{
					DOTween.To(() => arrRect_edges[i2].localPosition, (Vector3 a) =>
					{
						arrRect_edges[i2].localPosition = a;
					}, targetPosi, 0.5f);
				});
			}
			return;
		}
		TweenerCore<Vector3, Vector3, VectorOptions> t = DOTween.To(() => uiRect_middle.localScale, (Vector3 a) =>
		{
			uiRect_middle.localScale = a;
		}, 1.5f * Vector3.one, 0.4f);
		for (int num = 0; num < arrRect_edges.Length; num++)
		{
			Vector3 vector = edgePosi * edges[num];
			int i3 = num;
			DOTween.To(() => arrRect_edges[i3].localPosition, (Vector3 a) =>
			{
				arrRect_edges[i3].localPosition = a;
			}, 0.5f * vector, 0.4f);
		}
		t.OnComplete(() =>
		{
			Invoke("PlayCameraTween2", 0.2f);
		});
	}

	private void PlayCameraTween2()
	{
		TweenerCore<Vector3, Vector3, VectorOptions> t = DOTween.To(() => uiRect_middle.localScale, (Vector3 a) =>
		{
			uiRect_middle.localScale = a;
		}, Vector3.one, 0.4f);
		for (int num = 0; num < arrRect_edges.Length; num++)
		{
			Vector3 endValue = edgePosi * edges[num];
			int i1 = num;
			DOTween.To(() => arrRect_edges[i1].localPosition, (Vector3 a) =>
			{
				arrRect_edges[i1].localPosition = a;
			}, endValue, 0.4f);
		}
		t.OnComplete(() =>
		{
		});
	}
}
