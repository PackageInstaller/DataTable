using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Resource;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using Naninovel;
using UnityEngine;

namespace GameLogic.UI;

public class UICtrl_staticList : MonoBehaviour
{
	private static readonly string GENERAL_TABULATION = "UI_General_Tabulation";

	public UIPanel uiPanel;

	public Transform uiTrans_addTo;

	public GameObject uiComponent;

	public UIWidget uiComponentWidget;

	public GameObject uiBaseChapter;

	private List<Transform> _listComponent = new List<Transform>();

	private bool inited;

	private int _lastRow;

	private float _nowY;

	private int _lastChapterId = -1;

	private List<string> dramPlayList = new List<string>();

	public void RefreshData(List<GameData_DungeonDramaActivity> listDrama)
	{
		ResetPanelPosition();
		if (listDrama != null)
		{
			if (!inited)
			{
				inited = true;
				uiComponent.gameObject.SafeAddComponent<Animation>().AddClip(GLMisc.LoadUIAnimation(GENERAL_TABULATION), GENERAL_TABULATION);
				uiComponent.SetActive(value: false);
				uiBaseChapter.gameObject.SafeAddComponent<Animation>().AddClip(GLMisc.LoadUIAnimation(GENERAL_TABULATION), GENERAL_TABULATION);
				uiBaseChapter.SetActive(value: false);
			}
			ClearComponent();
			_lastRow = 0;
			_nowY = 0f;
			_lastChapterId = -1;
			updateUI(listDrama, 3);
		}
	}

	public void RefreshData(List<GameData_CatalogCG> listCg)
	{
		ResetPanelPosition();
		if (listCg != null)
		{
			if (!inited)
			{
				inited = true;
				uiComponent.gameObject.SafeAddComponent<Animation>().AddClip(GLMisc.LoadUIAnimation(GENERAL_TABULATION), GENERAL_TABULATION);
				uiComponent.SetActive(value: false);
				uiBaseChapter.gameObject.SafeAddComponent<Animation>().AddClip(GLMisc.LoadUIAnimation(GENERAL_TABULATION), GENERAL_TABULATION);
				uiBaseChapter.SetActive(value: false);
			}
			ClearComponent();
			_lastRow = 0;
			_nowY = 0f;
			_lastChapterId = -1;
			updateUI(listCg, 3);
		}
	}

	public void ResetPanelPosition()
	{
	}

	public void ClearComponent()
	{
		for (int num = _listComponent.Count - 1; num >= 0; num--)
		{
			_listComponent.get_Item(num).parent = null;
			Object.Destroy(_listComponent.get_Item(num).gameObject);
		}
		_listComponent.Clear();
	}

	private void updateUI(List<GameData_DungeonDramaActivity> listDrama, int columnNumber)
	{
		int num = -1;
		for (int i = 0; i < listDrama.Count; i++)
		{
			if (listDrama.get_Item(i) == null || listDrama.get_Item(i).chapterId == num)
			{
				continue;
			}
			num = listDrama.get_Item(i).chapterId;
			int num2 = i % columnNumber;
			if (num2 != 0)
			{
				int num3 = columnNumber - num2;
				for (int j = 0; j < num3; j++)
				{
					listDrama.Insert(i, null);
				}
				i += num3;
			}
		}
		for (int k = 0; k < listDrama.Count; k++)
		{
			createComponent(listDrama.get_Item(k), k, columnNumber);
		}
	}

	private void updateUI(List<GameData_CatalogCG> listCg, int columnNumber)
	{
		int num = -1;
		for (int i = 0; i < listCg.Count; i++)
		{
			if (listCg.get_Item(i) == null)
			{
				continue;
			}
			GameData_DungeonDramaActivity data = Singleton<DataHub>.Get().GetData<GameData_DungeonDramaActivity>(listCg.get_Item(i).dungeonId);
			if (data.chapterId == num)
			{
				continue;
			}
			num = data.chapterId;
			int num2 = i % columnNumber;
			if (num2 != 0)
			{
				int num3 = columnNumber - num2;
				for (int j = 0; j < num3; j++)
				{
					listCg.Insert(i, null);
				}
				i += num3;
			}
		}
		for (int k = 0; k < listCg.Count; k++)
		{
			int num4 = 0;
			int num5 = 0;
			GameData_CatalogCG gameData_CatalogCG = listCg.get_Item(k);
			if (gameData_CatalogCG == null)
			{
				createComponent(listCg.get_Item(k), k, columnNumber, Localization.Format("UI_CatalogStoryList_3", num4, num5));
				continue;
			}
			GameData_DungeonDramaActivity data2 = Singleton<DataHub>.Get().GetData<GameData_DungeonDramaActivity>(gameData_CatalogCG.dungeonId);
			if (data2 == null)
			{
				continue;
			}
			for (int l = 0; l < listCg.Count; l++)
			{
				if (listCg.get_Item(l) == null)
				{
					continue;
				}
				GameData_DungeonDramaActivity data3 = Singleton<DataHub>.Get().GetData<GameData_DungeonDramaActivity>(listCg.get_Item(l).dungeonId);
				if (data3 != null && data3.chapterId == data2.chapterId)
				{
					num5++;
					if (Singleton<CatalogMgr>.Get().IsDungeonFinish(listCg.get_Item(l).dungeonId))
					{
						num4++;
					}
				}
			}
			createComponent(listCg.get_Item(k), k, columnNumber, Localization.Format("UI_CatalogStoryList_3", num4, num5));
		}
	}

	private void createComponent(GameData_DungeonDramaActivity drama, int index, int columnNumber)
	{
		if (drama == null)
		{
			int num = (index + 1) / columnNumber;
			if (num != _lastRow)
			{
				_lastRow = num;
				_nowY -= uiComponentWidget.height;
			}
			return;
		}
		if (_lastChapterId != drama.chapterId)
		{
			_lastChapterId = drama.chapterId;
			GameObject gameObject = Object.Instantiate(uiBaseChapter.gameObject, uiTrans_addTo);
			gameObject.SetActive(value: true);
			Misc.SetLayer(gameObject, uiTrans_addTo.gameObject.layer);
			_listComponent.Add(gameObject.transform);
			GLMisc.SetLocalY(gameObject.transform, _nowY);
			UIWidget component = gameObject.GetComponent<UIWidget>();
			if (component != null)
			{
				_nowY -= component.height;
			}
			GameData_DungeonChapterActivity data = Singleton<DataHub>.Get().GetData<GameData_DungeonChapterActivity>(drama.chapterId);
			if (data != null)
			{
				GLMisc.SetText(gameObject.transform, "label_collectChapter", data.name);
			}
		}
		GameObject gameObject2 = Object.Instantiate(uiComponent.gameObject, uiTrans_addTo);
		gameObject2.SetActive(value: true);
		Misc.SetLayer(gameObject2, uiTrans_addTo.gameObject.layer);
		_listComponent.Add(gameObject2.transform);
		storyInit(drama, index, gameObject2.transform);
		repositionComponent(gameObject2.transform, index, columnNumber);
		int num2 = (index + 1) / columnNumber;
		if (num2 != _lastRow)
		{
			_lastRow = num2;
			_nowY -= uiComponentWidget.height;
		}
	}

	private void createComponent(GameData_CatalogCG cg, int index, int columnNumber, string unlockStr)
	{
		if (cg == null)
		{
			int num = (index + 1) / columnNumber;
			if (num != _lastRow)
			{
				_lastRow = num;
				_nowY -= uiComponentWidget.height;
			}
			return;
		}
		GameData_DungeonDramaActivity data = Singleton<DataHub>.Get().GetData<GameData_DungeonDramaActivity>(cg.dungeonId);
		if (data != null && _lastChapterId != data.chapterId)
		{
			_lastChapterId = data.chapterId;
			GameObject gameObject = Object.Instantiate(uiBaseChapter.gameObject, uiTrans_addTo);
			gameObject.SetActive(value: true);
			Misc.SetLayer(gameObject, uiTrans_addTo.gameObject.layer);
			_listComponent.Add(gameObject.transform);
			GLMisc.SetLocalY(gameObject.transform, _nowY);
			UIWidget component = gameObject.GetComponent<UIWidget>();
			if (component != null)
			{
				_nowY -= component.height;
			}
			GameData_DungeonChapterActivity data2 = Singleton<DataHub>.Get().GetData<GameData_DungeonChapterActivity>(data.chapterId);
			if (data2 != null)
			{
				GLMisc.SetText(gameObject.transform, "label_collectChapter", data2.name);
			}
			GLMisc.SetText(gameObject.transform, "label_collectChapter2", unlockStr);
		}
		GameObject gameObject2 = Object.Instantiate(uiComponent.gameObject, uiTrans_addTo);
		gameObject2.SetActive(value: true);
		Misc.SetLayer(gameObject2, uiTrans_addTo.gameObject.layer);
		_listComponent.Add(gameObject2.transform);
		cgInit(cg, index, gameObject2.transform);
		repositionComponent(gameObject2.transform, index, columnNumber);
		int num2 = (index + 1) / columnNumber;
		if (num2 != _lastRow)
		{
			_lastRow = num2;
			_nowY -= uiComponentWidget.height;
		}
	}

	private void repositionComponent(Transform trans, int index, int column)
	{
		int num = index % column;
		trans.localPosition = new Vector3(num * uiComponentWidget.width, _nowY, 0f);
	}

	private void storyInit(GameData_DungeonDramaActivity dramaData, int index, Transform trans)
	{
		GameData_Dungeon dungeonData = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(dramaData.ID);
		bool flag = dungeonData.subType == 3;
		GLMisc.SetActive(trans, "Content/sprite_comic", !flag);
		bool finished = Singleton<CatalogMgr>.Get().IsDungeonFinish(dramaData.ID);
		GLMisc.SetActive(trans, "Content/Lock", !finished);
		string text = dungeonData.name.Substring(dungeonData.name.LastIndexOf("-") + 1);
		int num = text.IndexOf("|");
		int.TryParse(text.Substring(0, (num > 0) ? num : 0), out var result);
		GLMisc.SetText(trans, "Content/label_name", $"STORY-{result:D2}");
		if (finished)
		{
			Sprite sprite = MonoSingleton<UIAtlasMgr>.Get().ActivityDungeonSup.GetSprite(dungeonData.mainLineIcon);
			GLMisc.SetUI2DSprite(trans, "Content/sprite_icon", sprite);
		}
		GLMisc.SetActive(trans, "Content/sprite_icon", finished);
		GLMisc.AddButtonListener(trans, () =>
		{
			if (!finished)
			{
				CommonUI.ShowFloatText(Localization.Get("UI_CatalogStoryList_LockTip"));
			}
			else if (Engine.GetService<IScriptPlayer>() != null)
			{
				dramPlayList.Clear();
				if (!string.IsNullOrEmpty(dungeonData.showStartDrama))
				{
					dramPlayList.Add($"Level{dungeonData.ID}");
				}
				if (!string.IsNullOrEmpty(dungeonData.showEndDrama))
				{
					dramPlayList.Add($"Level{dungeonData.ID}_end");
				}
				if (dramPlayList.Count > 0)
				{
					Singleton<ScenarioManager>.Get().PlayScenario(dramPlayList.get_Item(0));
				}
			}
		});
	}

	private void cgInit(GameData_CatalogCG cgData, int index, Transform trans)
	{
		GLMisc.SetText(trans, "Content/Unlock/label_index", $"{index + 1:D2}");
		bool flag = Singleton<CatalogMgr>.Get().IsDungeonFinish(cgData.dungeonId);
		GLMisc.SetActive(trans, "Content/Unlock", flag);
		GLMisc.SetActive(trans, "Content/Lock", !flag);
		UITexture uITexture = GLMisc.GetUITexture(trans, "Content/Unlock/Texture");
		if (flag)
		{
			string newValue = ((GLMisc.GetPlayerSex() == 1) ? "男" : "女");
			string path = cgData.texture.Replace("{PlayerSex}", newValue);
			Texture texture = Singleton<AssetsManager>.Get().Load<Texture>(path);
			GLMisc.SetUITexture(uITexture, texture);
			GLMisc.AddButtonListener(trans, () =>
			{
				Singleton<CatalogMgr>.Get().SelectCG = cgData;
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UI_CatalogCGShow });
			});
		}
		else
		{
			GLMisc.SetUITexture(uITexture, null);
			GLMisc.AddButtonListener(trans, null);
		}
	}
}
