using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleRogueDoubleBoss : UIModule
{
	private const string IMG_LEFT_BOSS = "img_leftBoss";

	private const string TXT_LEFT_BOSS_LEVEL = "txt_leftBossLevel";

	private const string IMG_BOSS_RIGHT = "img_bossRight";

	private const string TXT_RIGHT_BOSS_LEVEL = "txt_rightBossLevel";

	private const string BTN_CLICK = "btn_click";

	private const string IMG_PROP_LEFT1 = "img_propLeft1";

	private const string GO_PROP_LEFT1 = "go_propLeft1";

	private const string IMG_PROP_LEFT2 = "img_propLeft2";

	private const string GO_PROP_LEFT2 = "go_propLeft2";

	private const string IMG_PROP_RIGHT1 = "img_propRight1";

	private const string GO_PROP_RIGHT1 = "go_propRight1";

	private const string IMG_PROP_RIGHT2 = "img_propRight2";

	private const string GO_PROP_RIGHT2 = "go_propRight2";

	private LImageBinderWrap<string> m_imgLeftBoss;

	private LTextMeshProUGUIBinderWrap<string> m_txtLeftBossLevel;

	private LImageBinderWrap<string> m_imgBossRight;

	private LTextMeshProUGUIBinderWrap<string> m_txtRightBossLevel;

	private LButtonBinderWrap<UnityAction> m_btnClick;

	private LImageBinderWrap<string> m_imgPropLeft1;

	private GameObjectBinderWrapBool m_goPropLeft1;

	private LImageBinderWrap<string> m_imgPropLeft2;

	private GameObjectBinderWrapBool m_goPropLeft2;

	private LImageBinderWrap<string> m_imgPropRight1;

	private GameObjectBinderWrapBool m_goPropRight1;

	private LImageBinderWrap<string> m_imgPropRight2;

	private GameObjectBinderWrapBool m_goPropRight2;

	private int m_bossId1;

	private int m_bossId2;

	private int m_maxLevel;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgLeftBoss = new LImageBinderWrap<string>("img_leftBoss", bind);
		m_txtLeftBossLevel = new LTextMeshProUGUIBinderWrap<string>("txt_leftBossLevel", bind);
		m_imgBossRight = new LImageBinderWrap<string>("img_bossRight", bind);
		m_txtRightBossLevel = new LTextMeshProUGUIBinderWrap<string>("txt_rightBossLevel", bind);
		m_btnClick = new LButtonBinderWrap<UnityAction>("btn_click", bind);
		m_imgPropLeft1 = new LImageBinderWrap<string>("img_propLeft1", bind);
		m_goPropLeft1 = new GameObjectBinderWrapBool("go_propLeft1", bind);
		m_imgPropLeft2 = new LImageBinderWrap<string>("img_propLeft2", bind);
		m_goPropLeft2 = new GameObjectBinderWrapBool("go_propLeft2", bind);
		m_imgPropRight1 = new LImageBinderWrap<string>("img_propRight1", bind);
		m_goPropRight1 = new GameObjectBinderWrapBool("go_propRight1", bind);
		m_imgPropRight2 = new LImageBinderWrap<string>("img_propRight2", bind);
		m_goPropRight2 = new GameObjectBinderWrapBool("go_propRight2", bind);
	}

	public override void Created()
	{
		BindUIEvents();
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
	}

	public override void OnClose()
	{
		base.OnClose();
	}

	public override void Destroy()
	{
		base.Destroy();
	}

	private void BindUIEvents()
	{
		m_btnClick.Add = OpenBossDetail;
	}

	public override void SetOptions(UIModuleOptions options)
	{
		base.SetOptions(options);
		if (options is ModuleRogueDoubleBossParams moduleRogueDoubleBossParams)
		{
			m_bossId1 = moduleRogueDoubleBossParams.bossId1;
			m_bossId2 = moduleRogueDoubleBossParams.bossId2;
			m_maxLevel = moduleRogueDoubleBossParams.maxLevel;
		}
	}

	public void RefreshUI()
	{
		if (m_bossId1 == 0 || m_bossId2 == 0)
		{
			return;
		}
		TDEnemy data = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(m_bossId1);
		TDEnemy data2 = TDBaseTable<TDEnemyTable, TDEnemy, int>.GetData(m_bossId2);
		if (!(data == default(TDEnemy)) && !(data2 == default(TDEnemy)))
		{
			m_imgLeftBoss.Value = data.avatarTexture[0];
			m_imgBossRight.Value = data2.avatarTexture[0];
			m_txtLeftBossLevel.Value = m_maxLevel.ToString();
			m_txtRightBossLevel.Value = m_maxLevel.ToString();
			List<int> element = data.element;
			m_goPropLeft1.Value = false;
			m_goPropLeft2.Value = false;
			if (element.Count > 0)
			{
				m_goPropLeft1.Value = true;
				TDElementType data3 = TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(element.get_Item(0));
				m_imgPropLeft1.Value = data3.petElem[0];
			}
			if (element.Count > 1)
			{
				m_goPropLeft2.Value = true;
				TDElementType data4 = TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(element.get_Item(1));
				m_imgPropLeft2.Value = data4.petElem[0];
			}
			List<int> element2 = data2.element;
			m_goPropRight1.Value = false;
			m_goPropRight2.Value = false;
			if (element2.Count > 0)
			{
				m_goPropRight1.Value = true;
				TDElementType data5 = TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(element2.get_Item(0));
				m_imgPropRight1.Value = data5.petElem[0];
			}
			if (element2.Count > 1)
			{
				m_goPropRight2.Value = true;
				TDElementType data6 = TDBaseTable<TDElementTypeTable, TDElementType, int>.GetData(element2.get_Item(1));
				m_imgPropRight2.Value = data6.petElem[0];
			}
		}
	}

	private void OpenBossDetail()
	{
	}
}
