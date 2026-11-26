using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

[CSPage("pageLibraryBookNews")]
public class pageLibraryBookNews : Page
{
	protected const string ON_CLICK_CLOSE = "onClickClose";

	protected const string TXT_NAME = "txt_name";

	protected LButtonBinderWrap<UnityAction> m_onClickClose;

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected const string CONTENT_ROOT = "contentRoot";

	protected const string CONTENT_LEFT = "contentLeft";

	protected const string CONTENT_RIGHT = "contentRight";

	protected RectTransform m_contentRoot;

	protected RectTransform m_contentLeft;

	protected RectTransform m_contentRight;

	public override void BindComponent()
	{
		base.BindComponent();
		m_contentRoot = bind.GetComponent<RectTransform>("contentRoot");
		m_contentLeft = bind.GetComponent<RectTransform>("contentLeft");
		m_contentRight = bind.GetComponent<RectTransform>("contentRight");
		m_onClickClose = new LButtonBinderWrap<UnityAction>("onClickClose", bind);
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
	}

	public override void Created()
	{
		bind.SetAction("onClickClose", OnClickClose);
	}

	public override void OnPreOpen()
	{
		base.OnPreOpen();
		int idBySubId = TDLibrarySeriesTable.GetIdBySubId(20015);
		LibraryBookStore.GetStore().ReqBookReadBySeriesId(idBySubId);
		DelayRefresh().Forget();
	}

	private void OnClickClose()
	{
		UIManager.Close(name);
	}

	private async UniTaskVoid DelayRefresh()
	{
		await UniTask.DelayFrame(1);
		if (!(m_contentRoot == null) && !(m_contentLeft == null) && !(m_contentRight == null))
		{
			float y = Mathf.Max(m_contentLeft.sizeDelta.y, m_contentRight.sizeDelta.y);
			m_contentRoot.sizeDelta = new Vector2(m_contentRoot.sizeDelta.x, y);
			TDLibraryReadings data = TDBaseTable<TDLibraryReadingsTable, TDLibraryReadings, int>.GetData(20015);
			if (!(data == null))
			{
				bind.SetString("txt_name", data.author?.value ?? string.Empty);
			}
		}
	}
}
