using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class CellHomeDormBubble : UIModule
{
	private RectTransform m_cellRectTrans;

	private RectTransform m_emptyRectTrans;

	private RectTransform m_contentRectTrans;

	private LImage m_heroIconImg;

	private int m_index;

	private int m_listTotalCount;

	private float m_cellSpaceDisValue;

	private ulong m_heroGuid;

	private int m_heroId = -1;

	private string m_heroSpritePath;

	private float m_rootWidth;

	private float m_rootHeight;

	public override void Created()
	{
		m_emptyRectTrans = bind.GetComponent<RectTransform>("emptyRectTrans");
		m_contentRectTrans = bind.GetComponent<RectTransform>("contentRectTrans");
		m_heroIconImg = bind.GetComponent<LImage>("heroIconImg");
	}

	public override void Destroy()
	{
		m_heroIconImg = null;
		m_contentRectTrans = null;
		m_emptyRectTrans = null;
		m_cellRectTrans = null;
		base.Destroy();
	}

	public void RefreshData(int index, int totalCount, float cellSpace, ulong heroGuid, float rootWidth, float rootHeight, GameObject go)
	{
		m_index = index;
		m_listTotalCount = totalCount;
		m_cellSpaceDisValue = cellSpace;
		m_heroGuid = heroGuid;
		m_heroId = AzurWorld.playerMgr.myPlayerData.heroData.GetHero(m_heroGuid)?.configId ?? (-1);
		if (m_heroId == -1)
		{
			m_heroSpritePath = null;
		}
		else
		{
			int usingClothingId = AzurWorld.heroMgr.GetUsingClothingId(m_heroGuid, m_heroId);
			m_heroSpritePath = GameUtil.GetAvatarTexturePath(usingClothingId, 2);
		}
		m_rootWidth = rootWidth;
		m_rootHeight = rootHeight;
		m_cellRectTrans = go.GetComponent<RectTransform>();
	}

	public void RefreshView()
	{
		float y = 0f;
		float x;
		if (m_listTotalCount % 2 == 0)
		{
			int num = m_listTotalCount / 2;
			x = ((float)(m_index - num) + 0.5f) * m_cellSpaceDisValue;
		}
		else
		{
			int num2 = m_listTotalCount / 2;
			x = (float)(m_index - num2) * m_cellSpaceDisValue;
		}
		m_cellRectTrans.anchoredPosition = new Vector2(x, y);
		if (!string.IsNullOrEmpty(m_heroSpritePath))
		{
			m_heroIconImg.LoadSprite(m_heroSpritePath);
		}
		m_contentRectTrans.gameObject.SetActive(m_heroGuid != 0);
		m_emptyRectTrans.gameObject.SetActive(m_heroGuid == 0);
	}
}
