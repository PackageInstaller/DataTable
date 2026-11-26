using System;
using System.Collections.Generic;
using System.Linq;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Core;
using Azur.Gameplay.Rogue;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Framework.Managers;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Spine;
using Spine.Unity;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

[CSPage("PageRogueInsideCheckDragon")]
public class PageRogueInsideCheckDragon : Page, IEscSystem, IUISystem, IModuleEventSystem<ERogueCheck>
{
	public class ModuleRogueCheckDragon : UIModule, IModuleEventSystem<ERogueCheck>, IUISystem
	{
		private const string LIST_DRAGONVIEW_1 = "list_DragonView_1";

		private const string LIST_DRAGONVIEW_2 = "list_DragonView_2";

		private const string LIST_CARPVIEW = "list_CarpView";

		private const string BTN_CARP = "btn_carp";

		private const string CELLROGUEDRAGONDESC = "cellRogueDragonDesc";

		private const string SKELETONGRAPHIC = "SkeletonGraphic";

		private const string BTN_DRTAIL = "btn_detail";

		private const string LIST_ATTR = "list_Attr";

		private const string GO_ATTR = "go_attr";

		private const string RECT_LISTATTR = "rect_listAttr";

		private const string RECT_ARROW = "rect_arrow";

		private const string RECT_BGBLURIMG = "rect_bgBlurImg";

		private const string MODULEROGUEINSIDEPROPERTYPANEL = "moduleRogueInsidePropertyPanel";

		private LScrollListViewSampleAnim m_animList;

		private CellRogueDragonDesc m_cellRoguedragonDesc;

		private LList m_dragonList;

		private LList m_universalCarpLst;

		private LList m_list_Attr;

		private TableComponent<CellRogueDragonItem> m_rogueDragonLst;

		private TableComponent<CellRogueUniversalCarpItem> m_rogueCarpUniversalcarpLst;

		private TableComponent<CellRogueInsideAttr> m_rogueAttrLst;

		private LButton m_btnCarp;

		private LButton m_btnDetail;

		private SkeletonGraphic m_SkeletonGraphic;

		private GameObject m_go_attr;

		private RectTransform m_rect_listAttr;

		private RectTransform m_rectBtnAttr;

		private RectTransform m_bgBlurImg;

		private RectTransform m_rectArrow;

		private GridLayoutGroup m_gridGroup;

		private ModuleRoguePropertyPanel m_roguePropertyPanel;

		private TimerComponent m_time;

		private bool isFirst = true;

		private bool isToRightIngDrag = true;

		private bool isToLeftIngDrag = true;

		private bool isToSwitch = true;

		private int m_nowDragonId;

		private float m_startX;

		private float m_dragIngX;

		private float m_deltaX;

		private float m_cellWidth;

		private const string m_playAnimation_Idle = "RogueCheckItem_Idle";

		private const string m_playAnimation_Left = "RogueCheckItem_Left";

		private const string m_playAnimation_Right = "RogueCheckItem_Right";

		private Spine.AnimationState.TrackEntryDelegate completeDelegate;

		private List<int> m_dragonLst = new List<int>();

		private List<int> m_carpLst;

		private List<int> m_rogueCarpLst;

		private List<RogueItemBattleAttribute> m_rogueItemBattleAttribute;

		private Action m_action;

		private Action m_startAction;

		private Action m_stopAction;

		private Vector2 m_fourPcListAttr = new Vector2(-293.89f, -2.3f);

		private Vector2 m_fourMobileListAttr = new Vector2(-302.2f, -2.3f);

		private const float m_oneBgBlurImgY = -534.6f;

		private const float m_bgBlurImgY = -552f;

		private Vector2[] m_arrowPcY = new Vector2[4]
		{
			new Vector2(433.9f, -536.61f),
			new Vector2(575.2f, -536.6f),
			new Vector2(721.3f, -536.6f),
			new Vector2(873f, -554f)
		};

		private Vector2[] m_arrowMobileY = new Vector2[4]
		{
			new Vector2(-802.6f, 113f),
			new Vector2(-641.1f, 113f),
			new Vector2(-489.7f, 113f),
			new Vector2(-345.3f, 118.4f)
		};

		public override void Created()
		{
			m_cellRoguedragonDesc = AddModule<CellRogueDragonDesc, GameObject>(this, bind.GetComponent<RectTransform>("cellRogueDragonDesc").gameObject);
			m_rogueDragonLst = AddComponent<TableComponent<CellRogueDragonItem>>();
			m_rogueCarpUniversalcarpLst = AddComponent<TableComponent<CellRogueUniversalCarpItem>>();
			m_rogueAttrLst = AddComponent<TableComponent<CellRogueInsideAttr>>();
			m_SkeletonGraphic = bind.GetComponent<SkeletonGraphic>("SkeletonGraphic");
			m_universalCarpLst = bind.GetComponent<LList>("list_CarpView");
			m_list_Attr = bind.GetComponent<LList>("list_Attr");
			m_gridGroup = bind.GetComponent<LList>("list_Attr").gameObject.GetComponent<GridLayoutGroup>();
			m_btnCarp = bind.GetComponent<LButton>("btn_carp");
			m_btnDetail = bind.GetComponent<LButton>("btn_detail");
			m_rectBtnAttr = m_btnDetail.gameObject.GetComponent<RectTransform>();
			m_go_attr = bind.GetComponent<RectTransform>("go_attr").gameObject;
			m_rect_listAttr = bind.GetComponent<RectTransform>("rect_listAttr");
			m_bgBlurImg = bind.GetComponent<RectTransform>("rect_bgBlurImg");
			m_rectArrow = bind.GetComponent<RectTransform>("rect_arrow");
			LList universalCarpLst = m_universalCarpLst;
			universalCarpLst.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(universalCarpLst.onAddHandler, new Action<GameObject, int, bool>(AddUniversalCarp));
			LList list_Attr = m_list_Attr;
			list_Attr.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(list_Attr.onAddHandler, new Action<GameObject, int, bool>(AddListAttr));
			m_btnCarp.onClick.AddListener(OnOpenCarp);
			m_cellWidth = 390f;
			m_go_attr.SetActive(value: false);
			m_roguePropertyPanel = AddModule<ModuleRoguePropertyPanel, GameObject>(this, bind.GetComponent<RectTransform>("moduleRogueInsidePropertyPanel").gameObject);
			m_animList = bind.GetComponent<LScrollListViewSampleAnim>("list_DragonView_1");
			if (!AppConfigManager.IsPcPlatformForUI)
			{
				m_animList._ExRange = 312f;
				m_animList._StopDistance = 312f;
				m_animList._ItemWidth = 624f;
				m_btnDetail.onClick.AddListener(OnOpenModuleAttrPanel);
			}
			else
			{
				m_btnDetail.onPointerEnter.AddListener(OnPointEnter);
				m_btnDetail.onPointerExit.AddListener(OnPointExit);
			}
			m_animList.OnSelectCallback.AddListener(OnSnapItemFinish);
			m_dragonList = bind.GetComponent<LList>("list_DragonView_2");
			LList dragonList = m_dragonList;
			dragonList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(dragonList.onAddHandler, new Action<GameObject, int, bool>(AddRogueDragon));
			LScrollListViewSampleAnim animList = m_animList;
			animList.mOnBeginDragActionWithData = (Action<PointerEventData>)Delegate.Combine(animList.mOnBeginDragActionWithData, new Action<PointerEventData>(OnBeginDragIng));
			LScrollListViewSampleAnim animList2 = m_animList;
			animList2.mOnDragingActionWithData = (Action<PointerEventData>)Delegate.Combine(animList2.mOnDragingActionWithData, new Action<PointerEventData>(OnDragIng));
			LScrollListViewSampleAnim animList3 = m_animList;
			animList3.mOnEndDragActionWithData = (Action<PointerEventData>)Delegate.Combine(animList3.mOnEndDragActionWithData, new Action<PointerEventData>(OnEndDragIng));
			m_time = AddComponent<TimerComponent>();
		}

		public void AddAction(Action action, Action startAction, Action stopAction)
		{
			m_action = action;
			m_startAction = startAction;
			m_stopAction = stopAction;
		}

		public void SetListAnimIndex(int index)
		{
			m_animList.InitWithIndex(index);
		}

		public void InitModule(bool isExclusive, int dragonId = 0)
		{
			m_dragonLst.Clear();
			List<int> dragonList = AzurWorld.rogueMgr.rogueRuntimeData.dragonHolder.dragonList;
			if (dragonList != null)
			{
				foreach (int item in dragonList)
				{
					m_dragonLst.Add(item);
				}
			}
			if (dragonId != 0 && m_nowDragonId != 0)
			{
				m_nowDragonId = dragonId;
				m_cellRoguedragonDesc.SetDragonId(m_nowDragonId);
			}
			if (m_nowDragonId == 0)
			{
				m_carpLst = new List<int>();
				List<int> dragonEvolution = AzurWorld.rogueMgr.rogueRuntimeData.carpHolder.GetDragonEvolution(0);
				if (dragonEvolution != null)
				{
					m_carpLst = new List<int>(dragonEvolution.Count);
					foreach (int item2 in dragonEvolution)
					{
						m_carpLst.Add(item2);
					}
				}
				m_carpLst.Sort((int a, int b) =>
				{
					TDRogueCarp data = TDBaseTable<TDRogueCarpTable, TDRogueCarp, int>.GetData(a);
					TDRogueCarp data2 = TDBaseTable<TDRogueCarpTable, TDRogueCarp, int>.GetData(b);
					int num2 = ((data == null) ? 1 : 0);
					int value = ((data2 == null) ? 1 : 0);
					int num3 = num2.CompareTo(value);
					if (num3 != 0)
					{
						return num3;
					}
					if (data == null && data2 == null)
					{
						return 0;
					}
					int num4 = data.quality.CompareTo(data2.quality);
					return (num4 != 0) ? num4 : b.CompareTo(a);
				});
				m_nowDragonId = m_dragonLst.get_Item(0);
				m_cellRoguedragonDesc.SetDragonId(m_nowDragonId);
				m_universalCarpLst.totalCount = m_carpLst.Count;
				m_universalCarpLst.ReloadData();
				m_dragonList.totalCount = m_dragonLst.Count;
				m_dragonList.ReloadData();
				m_animList.UpdateScrollListData();
				OnRefreshAttr();
				if (m_rogueItemBattleAttribute != null)
				{
					int count = m_rogueItemBattleAttribute.Count;
					m_gridGroup.constraintCount = ((count > 6) ? 4 : Mathf.CeilToInt((float)count / 2f));
					float x = m_gridGroup.cellSize.x;
					float x2 = m_gridGroup.spacing.x;
					bool isPcPlatformForUI = AppConfigManager.IsPcPlatformForUI;
					if (count >= 2)
					{
						m_rect_listAttr.anchoredPosition = (isPcPlatformForUI ? m_fourPcListAttr : m_fourMobileListAttr);
					}
					int num = ((count > 6) ? 4 : Mathf.CeilToInt((float)count / 2f));
					if (isPcPlatformForUI)
					{
						m_bgBlurImg.anchoredPosition = ((num >= 4) ? new Vector2(1050.1f, -552f) : new Vector2(776.8f, -534.6f));
					}
					else
					{
						m_bgBlurImg.anchoredPosition = ((num >= 4) ? new Vector2(-48.64f, -555f) : new Vector2(-380f, -560f));
					}
					m_rectArrow.anchoredPosition = (isPcPlatformForUI ? m_arrowPcY[num - 1] : m_arrowMobileY[num - 1]);
					float x3 = (x + x2) * (float)num + 283.3f + ((!isPcPlatformForUI) ? (-22f) : 0f);
					m_rectBtnAttr.anchoredPosition = new Vector2(x3, -3f);
					m_list_Attr.totalCount = count;
					m_list_Attr.ReloadData();
				}
			}
			else
			{
				if (m_rogueDragonLst == null || !isExclusive)
				{
					return;
				}
				foreach (KeyValuePair<GameObject, CellRogueDragonItem> cell in m_rogueDragonLst.GetCells())
				{
					if (cell.Value.GetDragonId() == m_nowDragonId)
					{
						cell.Value.PlayAnim(isExclusive: true);
					}
					else
					{
						cell.Value.PlayAnim(isExclusive: false);
					}
				}
			}
		}

		private void OnSnapItemFinish(int index)
		{
			m_nowDragonId = m_dragonLst.get_Item(index);
			m_cellRoguedragonDesc.SetDragonId(m_nowDragonId);
		}

		private void AddRogueDragon(GameObject go, int index, bool isAnim)
		{
			CellRogueDragonItem cellRogueDragonItem = m_rogueDragonLst.Spawn(go, index);
			cellRogueDragonItem.SetDragonId(m_dragonLst.get_Item(index), isCheck: true);
			cellRogueDragonItem.RefreshPos();
			cellRogueDragonItem.m_IndexAction = MoveToNextItem;
		}

		private void OnBeginDragIng(PointerEventData eventData)
		{
			m_startX = eventData.position.x;
			isToRightIngDrag = true;
			isToLeftIngDrag = true;
			m_startAction?.Invoke();
		}

		private void OnDragIng(PointerEventData eventData)
		{
			m_dragIngX = eventData.position.x;
			if (m_dragIngX > m_startX && isToRightIngDrag)
			{
				m_deltaX = m_dragIngX - m_startX;
				if (m_deltaX >= m_cellWidth)
				{
					isToRightIngDrag = false;
					if (isToSwitch)
					{
						isToSwitch = false;
						m_SkeletonGraphic.AnimationState.SetAnimation(0, "RogueCheckItem_Left", loop: false);
						UpdateWatch();
					}
				}
			}
			else
			{
				if (!(m_dragIngX < m_startX) || !isToLeftIngDrag)
				{
					return;
				}
				m_deltaX = m_startX - m_dragIngX;
				if (m_deltaX >= m_cellWidth)
				{
					isToLeftIngDrag = false;
					if (isToSwitch)
					{
						isToSwitch = false;
						m_SkeletonGraphic.AnimationState.SetAnimation(0, "RogueCheckItem_Right", loop: false);
						UpdateWatch();
					}
				}
			}
		}

		private void OnEndDragIng(PointerEventData eventData)
		{
			m_time.RemoveTimer("endDragTime");
			m_time.AddTimerOnce("endDragTime", OnPlayAudio, 0.4f);
			m_stopAction?.Invoke();
		}

		private void OnPlayAudio(float dt)
		{
			AudioManager.Play("Play_SFX_System_UI_Roguelike_Halidom_Next");
		}

		private void UpdateWatch()
		{
			completeDelegate = (TrackEntry t) =>
			{
				isToSwitch = true;
				m_SkeletonGraphic.AnimationState.Complete -= completeDelegate;
				if (!string.IsNullOrEmpty("RogueCheckItem_Idle"))
				{
					m_SkeletonGraphic.AnimationState.SetAnimation(0, "RogueCheckItem_Idle", loop: true);
				}
			};
			m_SkeletonGraphic.AnimationState.Complete += completeDelegate;
		}

		private void MoveToNextItem(int id)
		{
			int index = 0;
			for (int i = 0; i < m_dragonLst.Count; i++)
			{
				if (m_dragonLst.get_Item(i) == id)
				{
					index = i;
				}
			}
			m_animList.SetIndex(index);
			if (m_nowDragonId != id)
			{
				OnPlayAudio(0f);
			}
			m_nowDragonId = id;
		}

		private void AddUniversalCarp(GameObject go, int index, bool isAnim)
		{
			m_rogueCarpUniversalcarpLst.Spawn(go, index).SetCarpId(m_carpLst.get_Item(index));
		}

		private void AddListAttr(GameObject go, int index, bool isAnim)
		{
			if (m_rogueItemBattleAttribute != null)
			{
				m_rogueAttrLst.Spawn(go, index).RefreshAttr(m_rogueItemBattleAttribute.get_Item(index));
			}
		}

		public void OnModuleEvent(UIEntity sender, ERogueCheck eve, BaseModuleEventArgs args)
		{
			if (eve == ERogueCheck.PropertyPanel)
			{
				m_go_attr.SetActive(value: false);
			}
			else
			{
				Emit(eve, args);
			}
		}

		private void OnOpenCarp()
		{
			AudioManager.Play("Play_SFX_System_UI_Roguelike_Halidom_CommonWill_Enter");
			if (m_carpLst.Count <= 0)
			{
				AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("tips_rogue_checkitem_nocarp_common"));
			}
			else
			{
				Emit(ERogueCheck.CarpUniversalView);
			}
		}

		private void OnRefreshAttr()
		{
			if (m_rogueCarpLst == null)
			{
				m_rogueCarpLst = new List<int>();
				List<int> carpList = AzurWorld.rogueMgr.rogueRuntimeData.carpHolder.carpList;
				if (carpList != null)
				{
					foreach (int item in carpList)
					{
						m_rogueCarpLst.Add(item);
					}
				}
			}
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			foreach (int item2 in m_dragonLst)
			{
				if (AzurWorld.rogueMgr.rogueRuntimeData.dragonHolder.dragonLevelDic.TryGetValue(item2, out var value))
				{
					dictionary.Add(item2, (value.m_NowLevel - 1 >= 0) ? (value.m_NowLevel - 1) : 0);
				}
			}
			m_rogueItemBattleAttribute = RogueAttrUtil.GetRogueItemAttr(m_dragonLst, dictionary, m_rogueCarpLst);
		}

		private void OnOpenModuleAttrPanel()
		{
			if (m_rogueItemBattleAttribute != null)
			{
				m_go_attr.SetActive(value: true);
				m_roguePropertyPanel.RefreshToAttr(m_rogueItemBattleAttribute);
			}
		}

		private void OnPointExit()
		{
			m_go_attr.SetActive(value: false);
		}

		private void OnPointEnter()
		{
			if (m_rogueItemBattleAttribute != null)
			{
				m_go_attr.SetActive(value: true);
				m_roguePropertyPanel.RefreshToAttr(m_rogueItemBattleAttribute);
			}
		}

		public override void OnClose()
		{
			base.OnClose();
			LScrollListViewSampleAnim animList = m_animList;
			animList.mOnBeginDragActionWithData = (Action<PointerEventData>)Delegate.Remove(animList.mOnBeginDragActionWithData, new Action<PointerEventData>(OnBeginDragIng));
			LScrollListViewSampleAnim animList2 = m_animList;
			animList2.mOnDragingActionWithData = (Action<PointerEventData>)Delegate.Remove(animList2.mOnDragingActionWithData, new Action<PointerEventData>(OnDragIng));
			LScrollListViewSampleAnim animList3 = m_animList;
			animList3.mOnEndDragActionWithData = (Action<PointerEventData>)Delegate.Remove(animList3.mOnEndDragActionWithData, new Action<PointerEventData>(OnEndDragIng));
			LList universalCarpLst = m_universalCarpLst;
			universalCarpLst.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(universalCarpLst.onAddHandler, new Action<GameObject, int, bool>(AddUniversalCarp));
			LList list_Attr = m_list_Attr;
			list_Attr.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(list_Attr.onAddHandler, new Action<GameObject, int, bool>(AddListAttr));
			m_btnCarp.onClick.RemoveListener(OnOpenCarp);
			if (!AppConfigManager.IsPcPlatformForUI)
			{
				m_btnDetail.onClick.RemoveListener(OnOpenModuleAttrPanel);
			}
			else
			{
				m_btnDetail.onPointerEnter.RemoveListener(OnPointEnter);
				m_btnDetail.onPointerExit.RemoveListener(OnPointExit);
			}
			m_animList.OnSelectCallback.RemoveListener(OnSnapItemFinish);
			LList dragonList = m_dragonList;
			dragonList.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(dragonList.onAddHandler, new Action<GameObject, int, bool>(AddRogueDragon));
			m_time.ClearTimer();
		}
	}

	public class CellRogueDragonItem : UIModule
	{
		private const string LIST_CARP = "list_carp";

		private const string TXT_DRAGONNUM = "txt_dragonNum";

		private const string IMG_DRAGON_ICON = "img_dragonIcon";

		private const string IMG_DRAGON_ICON_DESA = "img_dragonIcon_desa";

		private const string IMG_QUALITY = "img_Quality";

		private const string IMG_LEVEL = "img_Level";

		private const string BTN_ONCLICKINDEX = "btn_onClickIndex";

		private const string ANIM_BOARD = "anim_board";

		private TDRogueDragon m_rogueDragon;

		private TableComponent<CellRogueCarpItem> m_carpLst;

		private LTextMeshProUGUI txt_dragonNum;

		private LList m_listCarp;

		private LImage img_Quality;

		private LImage img_dragonIcon;

		private LImage img_dragonIcon_desa;

		private LImage img_dragonLevel;

		private LButton btn_onClickIndex;

		private UnityEngine.Animation m_anim_board;

		private List<Vector2[]> m_lstPos;

		private int m_Id;

		private string levelStr = "UI/Atlas/DungeonNum/tex_dungeon_dec_numA";

		private int m_nowDragonLevel = 1;

		private bool m_isCheck;

		private List<int> m_carpIdLst;

		public Action<int> m_IndexAction;

		public override void Created()
		{
			m_carpLst = AddComponent<TableComponent<CellRogueCarpItem>>();
			m_listCarp = bind.GetComponent<LList>("list_carp");
			txt_dragonNum = bind.GetComponent<LTextMeshProUGUI>("txt_dragonNum");
			img_dragonIcon = bind.GetComponent<LImage>("img_dragonIcon");
			img_dragonIcon_desa = bind.GetComponent<LImage>("img_dragonIcon_desa");
			img_Quality = bind.GetComponent<LImage>("img_Quality");
			img_dragonLevel = bind.GetComponent<LImage>("img_Level");
			btn_onClickIndex = bind.GetComponent<LButton>("btn_onClickIndex");
			m_anim_board = bind.GetComponent<UnityEngine.Animation>("anim_board");
			LList listCarp = m_listCarp;
			listCarp.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(listCarp.onAddHandler, new Action<GameObject, int, bool>(AddCarpItem));
			btn_onClickIndex.onClick.AddListener(OnClickIndex_Btn);
		}

		public override void OnClose()
		{
			LList listCarp = m_listCarp;
			listCarp.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(listCarp.onAddHandler, new Action<GameObject, int, bool>(AddCarpItem));
			btn_onClickIndex.onClick.RemoveListener(OnClickIndex_Btn);
		}

		public void Refresh()
		{
			if (m_rogueDragon != null)
			{
				int num = 0;
				if (AzurWorld.rogueMgr.rogueRuntimeData.dragonHolder.dragonLevelDic.ContainsKey(m_Id))
				{
					num = AzurWorld.rogueMgr.rogueRuntimeData.dragonHolder.dragonLevelDic.get_Item(m_Id).m_NowLevel - 1;
				}
				img_dragonLevel.LoadSprite(levelStr + (num + 1));
				txt_dragonNum.text = AzurWorld.rogueMgr.rogueRuntimeData.carpHolder.GetTypeCount(m_rogueDragon.needCarpType).ToString();
				string icon = m_rogueDragon.GetIcon(num);
				img_dragonIcon.LoadSprite(icon);
				img_dragonIcon_desa.LoadSprite(icon);
			}
		}

		public void RefreshPos()
		{
			m_nowDragonLevel = 1;
			int num = m_rogueDragon.maxLevelNum + 2;
			m_lstPos = new List<Vector2[]>(num);
			float radius = 328f;
			float num2 = -60f;
			float num3 = (240f - num2) / (float)(num - 1);
			for (int i = 1; i < num - 1; i++)
			{
				float num4 = num2 + (float)i * num3;
				float angle = num4 - num3 / 2f;
				Vector2 vector = CalculatePosition(num4, radius);
				Vector2 vector2 = CalculatePosition(angle, radius);
				m_lstPos.Add(new Vector2[2] { vector, vector2 });
			}
			List<int> dragonEvolution = AzurWorld.rogueMgr.rogueRuntimeData.carpHolder.GetDragonEvolution(m_rogueDragon.needCarpType);
			m_carpIdLst = new List<int>();
			for (int j = 0; j < m_rogueDragon.maxLevelNum; j++)
			{
				if (dragonEvolution != null && j < Enumerable.Count(dragonEvolution))
				{
					m_carpIdLst.Add(dragonEvolution.get_Item(j));
				}
				else
				{
					m_carpIdLst.Add(0);
				}
			}
			m_listCarp.totalCount = m_rogueDragon.maxLevelNum;
			m_listCarp.ReloadData();
		}

		public void SetDragonId(int id, bool isCheck = false)
		{
			m_Id = id;
			m_isCheck = isCheck;
			m_rogueDragon = TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetData(m_Id);
			Refresh();
		}

		public void PlayAnim(bool isExclusive)
		{
			if (isExclusive)
			{
				m_anim_board.Play("anim_rogue_insidedragon_cur_open");
			}
			else
			{
				m_anim_board.Play("anim_rogue_insidedragon_normal_open");
			}
		}

		private void AddCarpItem(GameObject go, int index, bool isAnim)
		{
			go.name = $"cellCarpltem_{index}";
			CellRogueCarpItem cellRogueCarpItem = m_carpLst.Spawn(go, index);
			bool isShowLevel = false;
			if (m_rogueDragon.maxLevel > 1)
			{
				int num = index + 1;
				if (m_rogueDragon.carpTypeNeedLevelUp.ContainsKey(m_nowDragonLevel) && m_nowDragonLevel < m_rogueDragon.maxLevel && num >= m_rogueDragon.carpTypeNeedLevelUp.get_Item(m_nowDragonLevel))
				{
					isShowLevel = true;
					m_nowDragonLevel++;
				}
			}
			int index2 = m_lstPos.Count - 1 - index;
			cellRogueCarpItem.Refresh(isShowLevel, m_carpIdLst.get_Item(index), m_lstPos.get_Item(index2));
			if (m_isCheck)
			{
				cellRogueCarpItem.m_btnCheck = OnClickCheck;
			}
		}

		private Vector2 CalculatePosition(float angle, float radius)
		{
			float f = MathF.PI / 180f * angle;
			float x = radius * Mathf.Cos(f);
			float y = radius * Mathf.Sin(f);
			return new Vector2(x, y);
		}

		public int GetDragonId()
		{
			return m_Id;
		}

		private void OnClickCheck()
		{
			if (m_Id != 0)
			{
				CellRogueCheckArgs cellRogueCheckArgs = ClassManager.Get<CellRogueCheckArgs>();
				cellRogueCheckArgs.dragonId = m_Id;
				Emit(ERogueCheck.DragonExclusiveView, (BaseModuleEventArgs)cellRogueCheckArgs);
			}
		}

		private void OnClickIndex_Btn()
		{
			m_IndexAction?.Invoke(m_Id);
		}
	}

	public class CellRogueCarpItem : UIModule
	{
		private const string RECTCONTENT = "rect_content";

		private const string GO_DRAGONLEVEL = "go_dragonLevel";

		private const string BTNCHECK = "btn_check";

		private const string rectCellIconCircle = "rectCellIconCircle";

		private RectTransform m_rectContent;

		private RectTransform m_rectdragonLevel;

		private LButton m_btn_check;

		private CellIconCircle iconCircle;

		private int m_id;

		public Action m_btnCheck;

		public override void Created()
		{
			m_rectContent = bind.GetComponent<RectTransform>("rect_content");
			m_rectdragonLevel = bind.GetComponent<RectTransform>("go_dragonLevel");
			m_btn_check = bind.GetComponent<LButton>("btn_check");
			iconCircle = AddModule<CellIconCircle, GameObject>(this, bind.GetComponent<RectTransform>("rectCellIconCircle").gameObject);
			m_btn_check.onClick.AddListener(OnClickCheck);
		}

		public void Refresh(bool isShowLevel, int carpId, Vector2[] pos)
		{
			m_rectContent.localPosition = pos[0];
			m_rectdragonLevel.gameObject.SetActive(value: false);
			iconCircle?.SetActive(carpId != 0);
			if (isShowLevel)
			{
				m_rectdragonLevel.gameObject.SetActive(value: true);
				m_rectdragonLevel.localPosition = new Vector2(pos[1].x - pos[0].x, pos[1].y - pos[0].y);
			}
			SetCarpId(carpId);
		}

		private void SetCarpId(int id)
		{
			m_id = id;
			TDRogueCarp data = TDBaseTable<TDRogueCarpTable, TDRogueCarp, int>.GetData(m_id);
			if (data != null)
			{
				string icon = data.littleicon[0];
				iconCircle.SetIconAndQuality(icon, data.quality + 2);
				iconCircle.SetHasFrame(hasFrame: false);
				iconCircle.SetNoTip(active: true);
			}
		}

		private void OnClickCheck()
		{
			m_btnCheck?.Invoke();
		}

		public override void OnPreOpen()
		{
		}

		public override void OnClose()
		{
			base.OnClose();
			m_btn_check.onClick.RemoveListener(OnClickCheck);
		}
	}

	public class CellRogueUniversalCarpItem : UIModule
	{
		private CellIconCircle iconCircle;

		private const string rectCellIconCircle = "rectCellIconCircle";

		private int m_Id;

		public override void Created()
		{
			iconCircle = AddModule<CellIconCircle, GameObject>(this, bind.GetComponent<RectTransform>("rectCellIconCircle").gameObject);
		}

		public void SetCarpId(int id)
		{
			m_Id = id;
			Refresh();
		}

		private void Refresh()
		{
			TDRogueCarp data = TDBaseTable<TDRogueCarpTable, TDRogueCarp, int>.GetData(m_Id);
			if (data != null)
			{
				string icon = data.littleicon[0];
				iconCircle.SetIconAndQuality(icon, data.quality + 2);
				iconCircle.SetNoTip(active: true);
			}
		}
	}

	private class CellRogueDragonDesc : UIModule
	{
		private const string TXT_DRAGON_NAME = "txt_dragonName";

		private const string TXT_DESC_MAIN = "txt_desc_main";

		private const string BTN_CLICK = "btn_click";

		private LTextMeshProUGUI m_txtDragonName;

		private LTextMeshProUGUI m_txtDescMain;

		private LButton m_btnClick;

		private int m_Id;

		private string m_SimpleDesc;

		public override void Created()
		{
			m_txtDragonName = bind.GetComponent<LTextMeshProUGUI>("txt_dragonName");
			m_txtDescMain = bind.GetComponent<LTextMeshProUGUI>("txt_desc_main");
			m_btnClick = bind.GetComponent<LButton>("btn_click");
			m_btnClick.onClick.AddListener(OnClickOpenDragon);
		}

		public void SetDragonId(int id)
		{
			m_Id = id;
			Refresh();
		}

		private void Refresh()
		{
			TDRogueDragon data = TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetData(m_Id);
			if (data != null)
			{
				int index = 0;
				if (AzurWorld.rogueMgr.rogueRuntimeData.dragonHolder.dragonLevelDic.ContainsKey(m_Id))
				{
					index = AzurWorld.rogueMgr.rogueRuntimeData.dragonHolder.dragonLevelDic.get_Item(m_Id).m_NowLevel - 1;
				}
				m_txtDragonName.text = data.name.value;
				m_SimpleDesc = data.newsimpleDesc.get_Item(index).value;
				m_txtDescMain.text = m_SimpleDesc;
				if (!AppConfigManager.IsPcPlatformForUI)
				{
					m_txtDescMain.fontSize = 22f;
					m_txtDescMain.lineSpacing = 24.44f;
				}
			}
		}

		private void OnClickOpenDragon()
		{
			if (m_Id != 0)
			{
				AudioManager.Play("Play_SFX_System_UI_Roguelike_Halidom_Examine_Enter");
				CellRogueCheckArgs cellRogueCheckArgs = ClassManager.Get<CellRogueCheckArgs>();
				cellRogueCheckArgs.dragonId = m_Id;
				Emit(ERogueCheck.DragonExclusiveView, (BaseModuleEventArgs)cellRogueCheckArgs);
			}
		}

		public void ShowBtn(bool isShow)
		{
			m_btnClick.gameObject.SetActive(isShow);
		}

		public override void OnClose()
		{
			base.OnClose();
			m_btnClick.onClick.RemoveListener(OnClickOpenDragon);
		}
	}

	public class ModuleRogueDragonExclusive : UIModule
	{
		private const string CELLROGUEDRAGON = "cellRogueDragon";

		private const string LIST_CARPITEM = "List_carpView";

		private const string CELLROGUEDRAGONDESC = "cellRogueDragonDesc";

		private const string BTN_ARROWLEFT = "btn_arrowLeft";

		private const string BTN_ARROWRIGHT = "btn_arrowRight";

		private const string LIST_ATTR = "list_attributionDetail";

		private const string LIST_DRAGONLEVEL = "list_dragonLevelDesc";

		private const string GO_EMPTY = "go_empty";

		private const string RECT_ATTRBG = "rect_attrBg";

		private const string WHITEBG_1 = "whiteBg_1";

		private const string WHITEBG_2 = "whiteBg_2";

		private const string LAYOUT_RIGHTINFO = "layout_RightInfo";

		private CellRogueDragonItem m_cellRogueDragon;

		private CellRogueDragonDesc m_cellRoguedragonDesc;

		private TableComponent<CellRogueCarpPattern> m_carpTable;

		private TableComponent<CellRogueInsideAttr> m_attrTable;

		private TableComponent<CellRogueDragonLevelDesc> m_dragonDescTable;

		private LGridView m_carpGridView;

		private LGridView m_attrGridView;

		private LList m_dragonLevelLst;

		private LButton m_arrowLeft;

		private LButton m_arrowRight;

		private GameObject m_goLeft;

		private GameObject m_goRight;

		private GameObject m_empty;

		private GameObject m_whiteBg_1;

		private GameObject m_whiteBg_2;

		private RectTransform m_rect_attrBg;

		private VerticalLayoutGroup m_levelDescLayout;

		private VerticalLayoutGroup m_layout_RightInfo;

		private int m_dragonId;

		private int m_dragonIndex;

		private int m_dragonLevel;

		private List<int> m_carpDragonExclusive;

		private List<int> m_dragonLst;

		private List<RogueItemBattleAttribute> m_allBattleAttributes;

		private TDRogueDragon m_rogueDragon;

		public override void Created()
		{
			m_cellRogueDragon = AddModule<CellRogueDragonItem, GameObject>(this, bind.GetComponent<RectTransform>("cellRogueDragon").gameObject);
			m_cellRoguedragonDesc = AddModule<CellRogueDragonDesc, GameObject>(this, bind.GetComponent<RectTransform>("cellRogueDragonDesc").gameObject);
			m_carpGridView = bind.GetComponent<LGridView>("List_carpView");
			m_attrGridView = bind.GetComponent<LGridView>("list_attributionDetail");
			m_dragonLevelLst = bind.GetComponent<LList>("list_dragonLevelDesc");
			m_empty = bind.GetComponent<RectTransform>("go_empty").gameObject;
			m_whiteBg_1 = bind.GetComponent<RectTransform>("whiteBg_1").gameObject;
			m_whiteBg_2 = bind.GetComponent<RectTransform>("whiteBg_2").gameObject;
			m_rect_attrBg = bind.GetComponent<RectTransform>("rect_attrBg");
			m_layout_RightInfo = bind.GetComponent<VerticalLayoutGroup>("layout_RightInfo");
			m_levelDescLayout = m_dragonLevelLst.gameObject.GetComponent<VerticalLayoutGroup>();
			m_carpTable = AddComponent<TableComponent<CellRogueCarpPattern>>();
			m_attrTable = AddComponent<TableComponent<CellRogueInsideAttr>>();
			m_dragonDescTable = AddComponent<TableComponent<CellRogueDragonLevelDesc>>();
			LGridView carpGridView = m_carpGridView;
			carpGridView.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(carpGridView.cellOnUseDelegate, new CellOnUseDelegate(AddCarpExclusive));
			LGridView attrGridView = m_attrGridView;
			attrGridView.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(attrGridView.cellOnUseDelegate, new CellOnUseDelegate(AddRogueAttr));
			LList dragonLevelLst = m_dragonLevelLst;
			dragonLevelLst.onAddHandler = (Action<GameObject, int, bool>)Delegate.Combine(dragonLevelLst.onAddHandler, new Action<GameObject, int, bool>(AddRogueDesc));
			m_arrowLeft = bind.GetComponent<LButton>("btn_arrowLeft");
			m_arrowRight = bind.GetComponent<LButton>("btn_arrowRight");
			m_arrowLeft.onClick.AddListener(OnClickLeft);
			m_arrowRight.onClick.AddListener(OnClickRight);
			m_goLeft = m_arrowLeft.gameObject;
			m_goRight = m_arrowRight.gameObject;
			m_attrGridView.movementType = LScrollRect.MovementType.Clamped;
		}

		public void InitModule(int id)
		{
			m_dragonId = id;
			if (m_dragonLst == null)
			{
				m_dragonLst = new List<int>();
			}
			m_dragonLst.Clear();
			List<int> dragonList = AzurWorld.rogueMgr.rogueRuntimeData.dragonHolder.dragonList;
			if (dragonList != null)
			{
				for (int i = 0; i < dragonList.Count; i++)
				{
					if (dragonList.get_Item(i) == m_dragonId)
					{
						m_dragonIndex = i;
					}
					m_dragonLst.Add(dragonList.get_Item(i));
				}
			}
			bool active = m_dragonLst.Count != 1;
			m_goLeft.SetActive(active);
			m_goRight.SetActive(active);
			if (m_cellRogueDragon != null && m_dragonId != 0)
			{
				m_cellRogueDragon.SetDragonId(m_dragonId);
				m_cellRogueDragon.RefreshPos();
				m_cellRoguedragonDesc.SetDragonId(m_dragonId);
				m_cellRoguedragonDesc.ShowBtn(isShow: false);
				Refresh();
			}
		}

		private void Refresh()
		{
			m_rogueDragon = TDBaseTable<TDRogueDragonTable, TDRogueDragon, int>.GetData(m_dragonId);
			m_empty.SetActive(value: false);
			if (AppConfigManager.IsPcPlatformForUI)
			{
				m_carpGridView.Padding.left = -6;
				m_carpGridView.Padding.top = -10;
				m_carpGridView.Padding.bottom = -8;
				m_levelDescLayout.padding.left = 145;
				m_layout_RightInfo.padding.left = -20;
				m_layout_RightInfo.padding.top = 101;
			}
			else
			{
				m_layout_RightInfo.padding.left = -22;
				m_layout_RightInfo.padding.top = 184;
				m_carpGridView.Padding.left = -231;
				m_carpGridView.Padding.top = -20;
				m_carpGridView.Padding.bottom = -25;
				m_levelDescLayout.padding.left = 163;
			}
			if (!(m_rogueDragon != null))
			{
				return;
			}
			List<int> dragonEvolution = AzurWorld.rogueMgr.rogueRuntimeData.carpHolder.GetDragonEvolution(m_rogueDragon.needCarpType);
			if (dragonEvolution != null)
			{
				m_carpDragonExclusive = new List<int>(dragonEvolution.Count);
				foreach (int item in dragonEvolution)
				{
					m_carpDragonExclusive.Add(item);
				}
				if (dragonEvolution.Count == 0)
				{
					m_empty.SetActive(value: true);
				}
				m_carpGridView.totalCount = dragonEvolution.Count;
			}
			else
			{
				m_carpGridView.totalCount = 0;
				m_empty.SetActive(value: true);
			}
			m_carpGridView.ReloadData();
			RefreshDragonDesc();
			RefreshAttr(dragonEvolution);
		}

		private void RefreshDragonDesc()
		{
			if (AzurWorld.rogueMgr.rogueRuntimeData.dragonHolder.dragonLevelDic.ContainsKey(m_dragonId))
			{
				m_dragonLevel = AzurWorld.rogueMgr.rogueRuntimeData.dragonHolder.dragonLevelDic.get_Item(m_dragonId).m_NowLevel - 1;
			}
			m_dragonLevelLst.totalCount = m_rogueDragon.newfullDesc.Count;
			m_dragonLevelLst.ReloadData();
		}

		private void RefreshAttr(List<int> carpLst)
		{
			m_allBattleAttributes = RogueAttrUtil.GetRogueDragonExclusiveAttr(m_dragonId, m_dragonLevel, carpLst);
			if (m_allBattleAttributes != null)
			{
				int count = m_allBattleAttributes.Count;
				m_whiteBg_1.SetActive(count > 2);
				m_whiteBg_2.SetActive(count > 6);
				if (count > 10)
				{
					m_attrGridView.movementType = LScrollRect.MovementType.Elastic;
				}
				int num = Mathf.CeilToInt((float)count / 2f) - 1;
				m_rect_attrBg.sizeDelta = new Vector2(763.1f, 65f + (float)(50 * ((num >= 0) ? num : 0)));
				m_attrGridView.totalCount = count;
				m_attrGridView.ReloadData();
			}
		}

		private void AddCarpExclusive(LTableViewCell cell, bool isStart, bool isReload)
		{
			m_carpTable.Spawn(cell.gameObject).SetCarpId(m_carpDragonExclusive.get_Item(cell.id));
		}

		private void AddRogueAttr(LTableViewCell cell, bool isStart, bool isReload)
		{
			m_attrTable.Spawn(cell.gameObject).RefreshAttr(m_allBattleAttributes.get_Item(cell.id));
		}

		private void AddRogueDesc(GameObject go, int index, bool isAnim)
		{
			CellRogueDragonLevelDesc cellRogueDragonLevelDesc = m_dragonDescTable.Spawn(go, index);
			bool isMeets = index <= m_dragonLevel;
			cellRogueDragonLevelDesc.SetMeets(isMeets, m_rogueDragon.newfullDesc.get_Item(index).value);
		}

		public int GetBySelectDragonId()
		{
			return m_dragonId;
		}

		public int GetBySelectDragonIndex()
		{
			return m_dragonIndex;
		}

		private void OnClickLeft()
		{
			m_dragonIndex--;
			if (m_dragonIndex < 0)
			{
				m_dragonIndex = m_dragonLst.Count - 1;
			}
			AudioManager.Play("Play_SFX_System_UI_Roguelike_Halidom_TabSwitch");
			InitModule(m_dragonLst.get_Item(m_dragonIndex));
		}

		private void OnClickRight()
		{
			m_dragonIndex++;
			if (m_dragonIndex >= m_dragonLst.Count)
			{
				m_dragonIndex = 0;
			}
			AudioManager.Play("Play_SFX_System_UI_Roguelike_Halidom_TabSwitch");
			InitModule(m_dragonLst.get_Item(m_dragonIndex));
		}

		public override void OnClose()
		{
			base.OnClose();
			LGridView carpGridView = m_carpGridView;
			carpGridView.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(carpGridView.cellOnUseDelegate, new CellOnUseDelegate(AddCarpExclusive));
			LGridView attrGridView = m_attrGridView;
			attrGridView.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(attrGridView.cellOnUseDelegate, new CellOnUseDelegate(AddRogueAttr));
			LList dragonLevelLst = m_dragonLevelLst;
			dragonLevelLst.onAddHandler = (Action<GameObject, int, bool>)Delegate.Remove(dragonLevelLst.onAddHandler, new Action<GameObject, int, bool>(AddRogueDesc));
			m_arrowLeft.onClick.RemoveListener(OnClickLeft);
			m_arrowRight.onClick.RemoveListener(OnClickRight);
		}
	}

	public class ModuleRogueCarpUniversal : UIModule
	{
		private const string LIST_CARPITEM = "List_carpView";

		private TableComponent<CellRogueCarpPattern> m_carpTable;

		private LGridView m_carpGridView;

		private List<int> m_carpLst;

		public override void Created()
		{
			m_carpGridView = bind.GetComponent<LGridView>("List_carpView");
			m_carpTable = AddComponent<TableComponent<CellRogueCarpPattern>>();
			LGridView carpGridView = m_carpGridView;
			carpGridView.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Combine(carpGridView.cellOnUseDelegate, new CellOnUseDelegate(AddCarpUniversal));
		}

		public void InitModule()
		{
			Refresh();
		}

		private void Refresh()
		{
			List<int> dragonEvolution = AzurWorld.rogueMgr.rogueRuntimeData.carpHolder.GetDragonEvolution(0);
			if (dragonEvolution == null)
			{
				return;
			}
			m_carpLst = new List<int>(dragonEvolution.Count);
			foreach (int item in dragonEvolution)
			{
				m_carpLst.Add(item);
			}
			m_carpGridView.totalCount = m_carpLst.Count;
			m_carpGridView.ReloadData();
		}

		private void AddCarpUniversal(LTableViewCell cell, bool isStart, bool isReload)
		{
			m_carpTable.Spawn(cell.gameObject).SetCarpId(m_carpLst.get_Item(cell.id));
		}

		public override void OnClose()
		{
			base.OnClose();
			LGridView carpGridView = m_carpGridView;
			carpGridView.cellOnUseDelegate = (CellOnUseDelegate)Delegate.Remove(carpGridView.cellOnUseDelegate, new CellOnUseDelegate(AddCarpUniversal));
		}
	}

	public class CellRogueCarpPattern : UIModule
	{
		private const string IMG_QUALITY = "img_quality";

		private const string IMG_BG_QUALITY = "img_bg_quality";

		private const string IMG_ICON = "img_icon";

		private const string TXT_NAME = "txt_name";

		private const string TXT_DESC = "txt_desc";

		private const string DESC_VIEW = "desc_view";

		private LImage m_imgQuality;

		private LImage m_imgBgQuality;

		private LImage m_imgIcon;

		private LTextMeshProUGUI m_txtName;

		private LTextMeshProUGUI m_txtDesc;

		private LScrollView m_descView;

		private RectTransform m_rectDescView;

		private int m_id;

		private string simpleDes = "";

		private const string tmpTxtQuality = "UI/Atlas/RoguePage/tex_rogue_nono_bg_sacred_quality_0";

		private const string tmpTxtBgQuality = "UI/Atlas/RoguePage/tex_rogue_nono_ray_sacred_artifact_s0";

		private Vector2 m_vectDesc_Pc = new Vector2(347.2432f, 78.416f);

		private Vector2 m_vectDesc_Pc_LongFour = new Vector2(347.2432f, 130f);

		private Vector2 m_vectDesc_Pc_Long = new Vector2(347.2432f, 110f);

		private Vector2 m_vectDesc_Mobile = new Vector2(352.7935f, 95.2857f);

		private Vector2 m_vectDesc_Mobile_LongFour = new Vector2(352.7935f, 130f);

		private Vector2 m_vectDesc_Mobile_Long = new Vector2(352.7935f, 110f);

		private const float THRESHOLD_SHORT = 40f;

		private const float THRESHOLD_MEDIUM = 100f;

		private const float THRESHOLD_LONG = 130f;

		public override void Created()
		{
			m_imgQuality = bind.GetComponent<LImage>("img_quality");
			m_imgBgQuality = bind.GetComponent<LImage>("img_bg_quality");
			m_imgIcon = bind.GetComponent<LImage>("img_icon");
			m_txtName = bind.GetComponent<LTextMeshProUGUI>("txt_name");
			m_txtDesc = bind.GetComponent<LTextMeshProUGUI>("txt_desc");
			if (bind.GetComponent<RectTransform>("desc_view") != null)
			{
				m_rectDescView = bind.GetComponent<RectTransform>("desc_view");
				m_descView = m_rectDescView.GetComponent<LScrollView>();
			}
		}

		public void SetCarpId(int id)
		{
			m_id = id;
			Refresh();
		}

		private void Refresh()
		{
			TDRogueCarp data = TDBaseTable<TDRogueCarpTable, TDRogueCarp, int>.GetData(m_id);
			if (!(data != null))
			{
				return;
			}
			m_txtName.text = data.simpleName.value;
			simpleDes = data.simpleDesc.value;
			m_imgQuality.LoadSprite("UI/Atlas/RoguePage/tex_rogue_nono_bg_sacred_quality_0" + data.quality);
			string path = string.Format("UI/Atlas/RoguePage/tex_rogue_nono_ray_sacred_artifact_s0" + data.quality);
			m_imgBgQuality.LoadSprite(path);
			string path2 = data.littleicon[0];
			m_imgIcon.LoadSprite(path2);
			m_txtDesc.text = simpleDes;
			bool isPcPlatformForUI = AppConfigManager.IsPcPlatformForUI;
			if (!(m_rectDescView != null))
			{
				return;
			}
			float preferredHeight = LayoutUtility.GetPreferredHeight(m_txtDesc.rectTransform);
			m_rectDescView.sizeDelta = (isPcPlatformForUI ? m_vectDesc_Pc : m_vectDesc_Mobile);
			if (preferredHeight > 40f)
			{
				if (preferredHeight > 100f)
				{
					m_rectDescView.anchoredPosition = (isPcPlatformForUI ? new Vector2(59.2f, -10f) : new Vector2(64.3f, -10f));
					if (preferredHeight > 130f)
					{
						m_rectDescView.sizeDelta = (isPcPlatformForUI ? m_vectDesc_Pc_LongFour : m_vectDesc_Mobile_LongFour);
					}
					else
					{
						m_rectDescView.sizeDelta = (isPcPlatformForUI ? m_vectDesc_Pc_Long : m_vectDesc_Mobile_Long);
					}
				}
				else
				{
					m_rectDescView.anchoredPosition = (isPcPlatformForUI ? new Vector2(59.2f, -11.292f) : new Vector2(64.3f, -16.2f));
				}
				m_descView.enabled = true;
			}
			else
			{
				m_rectDescView.anchoredPosition = (isPcPlatformForUI ? new Vector2(59.2f, -33.78f) : new Vector2(64.3f, -30.7f));
				m_descView.enabled = false;
			}
		}
	}

	public class CellRogueDragonLevelDesc : UIModule
	{
		private const string IMG_ICON = "img_icon";

		private const string IMG_LOCKICON = "img_lockIcon";

		private const string TXT_DESC = "txt_desc";

		private GameObject m_goIcon;

		private GameObject m_golockIcon;

		private LTextMeshProUGUI m_txtDesc;

		public override void Created()
		{
			m_goIcon = bind.GetComponent<RectTransform>("img_icon").gameObject;
			m_golockIcon = bind.GetComponent<RectTransform>("img_lockIcon").gameObject;
			m_txtDesc = bind.GetComponent<LTextMeshProUGUI>("txt_desc");
		}

		public void SetMeets(bool isMeets, string desc)
		{
			if (!isMeets)
			{
				Color color = m_txtDesc.color;
				color.a = 0.6f;
				m_txtDesc.color = color;
			}
			if (AppConfigManager.IsPcPlatformForUI)
			{
				m_txtDesc.fontSize = 28f;
				m_txtDesc.lineSpacing = 0f;
				m_txtDesc.characterSpacing = 5.65f;
			}
			else
			{
				m_txtDesc.fontSize = 26f;
				m_txtDesc.lineSpacing = 12f;
				m_txtDesc.characterSpacing = 2.76f;
			}
			m_goIcon.SetActive(isMeets);
			m_golockIcon.SetActive(!isMeets);
			m_txtDesc.text = desc;
		}
	}

	private const string MODULE_ROGUECHECKDRAGON = "moduleRogueCheckDragon";

	private const string MODULE_ROGUEDRAGONEXCLUSIVE = "moduleRogueDragonExclusive";

	private const string MODULE_ROGUECARPUNIVERSAL = "moduleRogueCarpUniversal";

	private const string GO_DRAGON = "go_Dragon";

	private const string GO_DRAGONEXCLUSIVE = "go_DragonExclusive";

	private const string GO_CARPUNIVERSAL = "go_CarpUniversal";

	private const string MODULECURRENCY = "moduleCurrency";

	private const string HORIZONLST = "horizonLst";

	private const string ANI_ROGUECHECK = "ani_RogueCheck";

	private const string ALPHACHECK = "alphaCheck";

	private const string ANIBG = "ani_bg";

	private const string Go_Light = "Go_Light";

	private GameObjectBinderWrapBool m_goDragon;

	private GameObjectBinderWrapBool m_goDragonExclusive;

	private GameObjectBinderWrapBool m_goCarpUniversal;

	private ModuleRogueCheckDragon m_checkDragon;

	private ModuleRogueDragonExclusive m_dragonExclusive;

	private ModuleRogueCarpUniversal m_carpUniversal;

	private ModuleCurrency m_moduleCurrency;

	private RectTransform m_horizonLst;

	private UnityEngine.Animation m_aniRogueCheck;

	private UnityEngine.Animation m_ani_bg;

	private CanvasGroup m_alphaCheck;

	private string m_animListShow = "anim_rogue_list_show";

	private string m_animListHide = "anim_rogue_list_hide";

	private ERogueCheck m_nowCheckView;

	public override void BindComponent()
	{
		base.BindComponent();
		m_goDragon = new GameObjectBinderWrapBool("go_Dragon", bind);
		m_goDragonExclusive = new GameObjectBinderWrapBool("go_DragonExclusive", bind);
		m_goCarpUniversal = new GameObjectBinderWrapBool("go_CarpUniversal", bind);
	}

	public override void Created()
	{
		m_checkDragon = AddModule<ModuleRogueCheckDragon, GameObject>(this, bind.GetComponent<RectTransform>("moduleRogueCheckDragon").gameObject);
		m_dragonExclusive = AddModule<ModuleRogueDragonExclusive, GameObject>(this, bind.GetComponent<RectTransform>("moduleRogueDragonExclusive").gameObject);
		m_carpUniversal = AddModule<ModuleRogueCarpUniversal, GameObject>(this, bind.GetComponent<RectTransform>("moduleRogueCarpUniversal").gameObject);
		m_moduleCurrency = AddModule<ModuleCurrency, GameObject>(this, bind.GetComponent<UIBinding>("moduleCurrency").gameObject);
		m_horizonLst = bind.GetComponent<RectTransform>("horizonLst");
		m_aniRogueCheck = bind.GetComponent<UnityEngine.Animation>("ani_RogueCheck");
		m_ani_bg = bind.GetComponent<UnityEngine.Animation>("ani_bg");
		m_alphaCheck = bind.GetComponent<CanvasGroup>("alphaCheck");
	}

	public override void OnPreOpen()
	{
		UIManager.EnableCubismMaskSetting(enable: false);
		OnChangeView(ERogueCheck.DragonView);
		AzurWorld.rogueMgr.RegisterEvent(ERogueEvent.RogueCurrencyUpdate, RefreshCurrency);
		RefreshCurrencyUpdate();
	}

	public override void OnOpen()
	{
		AudioManager.Play("Play_SFX_System_UI_Roguelike_Halidom_Open");
		AzurWorld.IntegrateMgr.TopBarModule.SetTopBarCloseFunc(OnCloseCheckView);
	}

	private void RefreshCurrency(ERogueEvent id, VarList args)
	{
		RefreshCurrencyUpdate();
	}

	private void RefreshCurrencyUpdate()
	{
		int rogueCurrencyId = AzurWorld.rogueMgr.rogueRuntimeData.currencyData.rogueCurrencyId;
		int rogueCurrencyNum = AzurWorld.rogueMgr.rogueRuntimeData.currencyData.rogueCurrencyNum;
		if (rogueCurrencyId != 0)
		{
			if (TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetData(rogueCurrencyId) != null)
			{
				m_moduleCurrency.AddCurrency(rogueCurrencyId, rogueCurrencyNum, isRogueInside: true);
			}
			LayoutRebuilder.ForceRebuildLayoutImmediate(m_horizonLst);
		}
	}

	public override void OnClose()
	{
		base.OnClose();
		AzurWorld.rogueMgr.UnregisterEvent(ERogueEvent.RogueCurrencyUpdate, RefreshCurrency);
		OnCloseCallback();
	}

	public void OnModuleEvent(UIEntity sender, ERogueCheck eve, BaseModuleEventArgs args)
	{
		int dragonId = 0;
		if (args != null)
		{
			dragonId = (args as CellRogueCheckArgs).dragonId;
		}
		OnChangeView(eve, dragonId);
	}

	private void OnChangeView(ERogueCheck checkType, int dragonId = 0, bool isExclusiveReturn = false)
	{
		if (checkType != ERogueCheck.DragonView && checkType != ERogueCheck.DragonExclusiveView && checkType != ERogueCheck.CarpUniversalView)
		{
			return;
		}
		bool isExclusive = false;
		if (m_nowCheckView == ERogueCheck.DragonExclusiveView)
		{
			m_aniRogueCheck.Play(m_animListShow);
			m_ani_bg.Play("anim_rogue_insidebg_normal");
			isExclusive = true;
		}
		if (isExclusiveReturn && checkType == ERogueCheck.DragonView)
		{
			m_checkDragon.SetListAnimIndex(m_dragonExclusive.GetBySelectDragonIndex());
		}
		m_goDragon.Value = checkType == ERogueCheck.DragonView;
		m_alphaCheck.alpha = ((checkType == ERogueCheck.DragonView) ? 1 : 0);
		m_goDragonExclusive.Value = checkType == ERogueCheck.DragonExclusiveView;
		m_goCarpUniversal.Value = checkType == ERogueCheck.CarpUniversalView;
		switch (checkType)
		{
		case ERogueCheck.DragonView:
			AudioManager.Play("Play_SFX_System_UI_Roguelike_Halidom_Enter");
			if (isExclusiveReturn)
			{
				m_checkDragon.InitModule(isExclusive, dragonId);
			}
			else
			{
				m_checkDragon.InitModule(isExclusive);
			}
			break;
		case ERogueCheck.DragonExclusiveView:
			m_ani_bg.Play("anim_rogue_insidebg_big");
			if (dragonId != 0)
			{
				m_dragonExclusive.InitModule(dragonId);
			}
			break;
		case ERogueCheck.CarpUniversalView:
			m_carpUniversal.InitModule();
			break;
		}
		m_nowCheckView = checkType;
	}

	public void OnEsc()
	{
		OnCloseCheckView();
	}

	private void OnCloseCheckView()
	{
		if (m_nowCheckView == ERogueCheck.CarpUniversalView || m_nowCheckView == ERogueCheck.DragonExclusiveView)
		{
			m_aniRogueCheck.Play(m_animListShow);
			if (m_nowCheckView == ERogueCheck.DragonExclusiveView)
			{
				OnChangeView(ERogueCheck.DragonView, m_dragonExclusive.GetBySelectDragonId(), isExclusiveReturn: true);
			}
			else
			{
				OnChangeView(ERogueCheck.DragonView);
			}
		}
		else
		{
			UIManager.Close<PageRogueInsideCheckDragon>();
		}
	}
}
