using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UICtrl_dungeonEntranceList : MonoBehaviour
{
	public Transform uiTrans_addTo;

	public UIPanel uiPanel_list;

	public Transform uiTrans_top;

	public Transform uiTrans_bot;

	[Header("HoldUp")]
	public GameObject uiObj_holdUpTop;

	public GameObject uiObj_holdUpTopRotate;

	public GameObject uiObj_holdUpBot;

	public GameObject uiObj_holdUpBotRotate;

	private List<UIComponent_dungeonEntrance> _listComponent = new List<UIComponent_dungeonEntrance>();

	private VecInt2 screenSize;

	public List<UIComponent_dungeonEntrance> ListComponent => _listComponent;

	private void Awake()
	{
		if (MonoSingleton<RenderMgr>.Valid())
		{
			int widthMainRT = MonoSingleton<RenderMgr>.Get().WidthMainRT;
			int heightMainRT = MonoSingleton<RenderMgr>.Get().HeightMainRT;
			if ((float)widthMainRT / (float)heightMainRT > GUIRoot.BASE_PIXEL_X / GUIRoot.BASE_PIXEL_Y)
			{
				float num = GUIRoot.BASE_PIXEL_Y / (float)Screen.height;
				screenSize = new VecInt2((int)(GUIRoot.BASE_PIXEL_X / num), heightMainRT);
			}
			else
			{
				screenSize = new VecInt2(widthMainRT, heightMainRT);
			}
		}
	}

	public void ClearComponent()
	{
		for (int i = 0; i < _listComponent.Count; i++)
		{
			GLMisc.ReleaseUIComponent(_listComponent.get_Item(i));
		}
		_listComponent.Clear();
	}

	public void RefreshData(List<GameData_DungeonDrama> listDrama, int chapterId)
	{
		ClearComponent();
		if (listDrama != null)
		{
			UpdateUI(listDrama, chapterId);
		}
	}

	public void FocusOnDungeon(GameData_DungeonDrama drama, bool latest)
	{
		if (drama == null)
		{
			return;
		}
		UIComponent_dungeonEntrance comp = null;
		for (int i = 0; i < _listComponent.Count; i++)
		{
			if (_listComponent.get_Item(i).Drama == drama && _listComponent.get_Item(i).Visible)
			{
				comp = _listComponent.get_Item(i);
			}
			else
			{
				_listComponent.get_Item(i).RefreshSelect(select: false);
			}
		}
		if (!(comp != null))
		{
			return;
		}
		float num = comp.transform.localPosition.y + uiTrans_addTo.localPosition.y;
		float maxPosY = GetMaxPosY();
		SpringPanel springPanel = null;
		if (num > 0f)
		{
			springPanel = SpringPanel.Begin(uiPanel_list.gameObject, new Vector3(uiPanel_list.transform.localPosition.x, 0f, uiPanel_list.transform.localPosition.z), 8f);
		}
		else
		{
			springPanel = ((!(maxPosY > num)) ? SpringPanel.Begin(uiPanel_list.gameObject, new Vector3(uiPanel_list.transform.localPosition.x, 0f - num, uiPanel_list.transform.localPosition.z), 8f) : SpringPanel.Begin(uiPanel_list.gameObject, new Vector3(uiPanel_list.transform.localPosition.x, 0f - maxPosY, uiPanel_list.transform.localPosition.z), 8f));
		}
		if (springPanel != null)
		{
			GameTimer.Create(0.33f, null, () =>
			{
				if (comp != null)
				{
					comp.RefreshSelect(latest);
				}
			});
		}
		else
		{
			comp.RefreshSelect(latest);
		}
	}

	private void UpdateUI(List<GameData_DungeonDrama> listDrama, int chapterId)
	{
		for (int i = 0; i < listDrama.Count; i++)
		{
			CreateComponent(listDrama.get_Item(i), chapterId, i);
		}
		for (int j = 0; j < _listComponent.Count; j++)
		{
			string[] array = _listComponent.get_Item(j).Drama.preLevel.Split('|');
			for (int k = 0; k < array.Length; k++)
			{
				if (!int.TryParse(array[k], out var result))
				{
					continue;
				}
				for (int l = 0; l < _listComponent.Count; l++)
				{
					if (_listComponent.get_Item(l).Drama.ID == result && _listComponent.get_Item(l).Visible)
					{
						Vector3 localPosition = _listComponent.get_Item(l).gameObject.transform.localPosition;
						_listComponent.get_Item(j).RefreshLine(localPosition);
						break;
					}
				}
			}
		}
	}

	private void CreateComponent(GameData_DungeonDrama dramaData, int chapterId, int order)
	{
		if (dramaData == null)
		{
			return;
		}
		GameData_Dungeon data = Singleton<DataHub>.Get().GetData<GameData_Dungeon>(dramaData.ID);
		if (data != null)
		{
			UIComponent_dungeonEntrance uIComponent = GLMisc.GetUIComponent<UIComponent_dungeonEntrance>(Name_UIComponent.UIComponent_dungeonEntrance, uiTrans_addTo);
			if (!(uIComponent == null))
			{
				uIComponent.gameObject.name = Name_UIComponent.UIComponent_dungeonEntrance + dramaData.ID;
				_listComponent.Add(uIComponent);
				uIComponent.Init(data, dramaData, chapterId, order + 1, uiPanel_list);
			}
		}
	}

	public void RefreshHoldUp()
	{
		for (int i = 0; i < _listComponent.Count; i++)
		{
			if (_listComponent.get_Item(i).Drama != null)
			{
				int iD = _listComponent.get_Item(i).Drama.ID;
				bool isHoldUp = Singleton<HoldUpManager>.Get().IsDungeonIsHoldUp(iD);
				_listComponent.get_Item(i).RefreshHoldUp(isHoldUp);
			}
		}
	}

	private void Update()
	{
		RefreshHoldUpArrow();
	}

	private void RefreshHoldUpArrow()
	{
		GLMisc.SetActive(uiObj_holdUpTop, in_enable: false);
		GLMisc.SetActive(uiObj_holdUpBot, in_enable: false);
		UIComponent_dungeonEntrance holdUpTaskComponent = GetHoldUpTaskComponent();
		if (holdUpTaskComponent == null)
		{
			return;
		}
		Camera uICamera = MonoSingleton<GUIRoot>.Get().UICamera;
		if (uICamera == null)
		{
			return;
		}
		Vector3 screenPositionFromWorldPosition = GLMisc.GetScreenPositionFromWorldPosition(uICamera, holdUpTaskComponent.transform.position);
		if (!GLMisc.IsPointInRect(in_rectCorner1: new Vector2((float)(Screen.width - screenSize.x) * 0.5f, 0f), in_rectCorner2: new Vector2((float)(Screen.width + screenSize.x) * 0.5f, screenSize.y), in_p: screenPositionFromWorldPosition))
		{
			Transform transform = ((screenPositionFromWorldPosition.y > 0f) ? uiObj_holdUpTop.transform : uiObj_holdUpBot.transform);
			Transform transform2 = ((screenPositionFromWorldPosition.y > 0f) ? uiObj_holdUpTopRotate.transform : uiObj_holdUpBotRotate.transform);
			GLMisc.SetActive(transform, in_enable: true);
			Vector3 screenPositionFromWorldPosition2 = GLMisc.GetScreenPositionFromWorldPosition(uICamera, transform.transform.position);
			Vector2 vector = new Vector2(0f, 1f);
			Vector2 vector2 = screenPositionFromWorldPosition - screenPositionFromWorldPosition2;
			vector2.Normalize();
			float num = Vector2.Angle(vector, vector2);
			if (Vector3.Cross(vector, vector2).z > 0f)
			{
				num = 360f - num;
			}
			num = 180f - num;
			Vector3 euler = new Vector3(0f, 0f, num);
			transform2.localRotation = Quaternion.Euler(euler);
		}
	}

	private UIComponent_dungeonEntrance GetHoldUpTaskComponent()
	{
		for (int i = 0; i < _listComponent.Count; i++)
		{
			if (_listComponent.get_Item(i) != null && _listComponent.get_Item(i).HoldUp)
			{
				return _listComponent.get_Item(i);
			}
		}
		return null;
	}

	private float GetMaxPosY()
	{
		float result = 0f;
		UIComponent_dungeonEntrance uIComponent_dungeonEntrance = _listComponent.get_Item(_listComponent.Count - 1);
		if (uIComponent_dungeonEntrance != null && uIComponent_dungeonEntrance.GetComponent<UIWidget>() != null)
		{
			result = uIComponent_dungeonEntrance.transform.localPosition.y + uiTrans_addTo.localPosition.y;
			result += uiPanel_list.GetViewSize().y / 2f;
			result += (float)(uIComponent_dungeonEntrance.GetComponent<UIWidget>().height / 2);
		}
		return result;
	}
}
