using System.Collections.Generic;

namespace UnityEngine.UI;

[AddComponentMenu("UI/BackgroupPrint", 11)]
public class BackgroupPrint : MonoBehaviour
{
	private bool m_isMeshDataChanged;

	private List<TextExpand.LinkInfo> m_linkInfoList;

	private Dictionary<Rect, Color> m_boxToColorDict = new Dictionary<Rect, Color>();

	private List<GameObject> m_bgImageList = new List<GameObject>();

	private GameObject m_bgImageItem;

	private TextExpand m_attachText;

	public TextExpand attachText
	{
		get
		{
			return m_attachText;
		}
		set
		{
			if (value != null)
			{
				if (m_attachText != null)
				{
					m_attachText.onMeshPopulateEnd.RemoveListener(OnMeshPopulateEnd);
				}
				m_attachText = value;
				m_attachText.onMeshPopulateEnd.AddListener(OnMeshPopulateEnd);
			}
		}
	}

	private void Start()
	{
		if (!(attachText != null))
		{
			if (transform.childCount != 0 && transform.GetComponentInChildren<TextExpand>(includeInactive: true) != null)
			{
				attachText = transform.GetComponentInChildren<TextExpand>(includeInactive: true);
			}
			if (!(m_bgImageItem != null))
			{
				m_bgImageItem = CreateBgImageItem();
				m_bgImageItem.transform.SetParent(transform, worldPositionStays: true);
				m_bgImageItem.SetActive(value: false);
				m_bgImageList.Add(m_bgImageItem);
			}
		}
	}

	private void Update()
	{
		if (!m_isMeshDataChanged)
		{
			return;
		}
		if (m_linkInfoList != null)
		{
			List<Rect> list = new List<Rect>();
			foreach (TextExpand.LinkInfo linkInfo in m_linkInfoList)
			{
				if (linkInfo.bgImageColor.a != 0f)
				{
					list.AddRange(linkInfo.boxes);
				}
				foreach (Rect box in linkInfo.boxes)
				{
					m_boxToColorDict.set_Item(box, linkInfo.bgImageColor);
				}
			}
			OnMeshChanged(list);
		}
		m_isMeshDataChanged = false;
		m_linkInfoList = null;
		m_boxToColorDict.Clear();
	}

	private void OnDestroy()
	{
		if (m_attachText != null)
		{
			m_attachText.onMeshPopulateEnd.RemoveListener(OnMeshPopulateEnd);
		}
	}

	private void OnMeshPopulateEnd(List<TextExpand.LinkInfo> _1)
	{
		m_isMeshDataChanged = true;
		m_linkInfoList = _1;
	}

	private GameObject CreateBgImageItem()
	{
		GameObject gameObject = DefaultControls.CreateImage(default);
		gameObject.transform.localScale = Vector3.one;
		gameObject.GetComponent<Image>().color = default;
		return gameObject;
	}

	private void OnMeshChanged(List<Rect> _1)
	{
		if (m_bgImageList.Count < _1.Count)
		{
			int num = _1.Count - m_bgImageList.Count;
			for (int i = 0; i < num; i++)
			{
				GameObject gameObject = GameObjectInstanteUtil.Instantiate(m_bgImageItem);
				gameObject.transform.SetParent(transform, worldPositionStays: true);
				m_bgImageList.Add(gameObject);
			}
		}
		for (int j = 0; j < m_bgImageList.Count; j++)
		{
			if (j < _1.Count)
			{
				GameObject gameObject2 = m_bgImageList.get_Item(j);
				gameObject2.GetComponent<RectTransform>().sizeDelta = _1.get_Item(j).size;
				Vector3 position = m_attachText.transform.TransformPoint(_1.get_Item(j).center);
				gameObject2.transform.position = position;
				gameObject2.transform.localScale = m_attachText.transform.localScale;
				gameObject2.GetComponent<Image>().color = m_boxToColorDict.get_Item(_1.get_Item(j));
				gameObject2.transform.SetAsFirstSibling();
				gameObject2.gameObject.SetActive(value: true);
			}
			else
			{
				m_bgImageList.get_Item(j).gameObject.SetActive(value: false);
			}
		}
	}
}
