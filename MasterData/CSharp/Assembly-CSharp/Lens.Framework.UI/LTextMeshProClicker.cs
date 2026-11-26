using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using Lens.Gameplay.UI;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Lens.Framework.UI;

public class LTextMeshProClicker : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
{
	private TMP_Text _tmpText;

	private const int LinkIndexNone = -1;

	private const int LinkIndexPinned = -2;

	private int _activeLinkIndex = -1;

	private bool _isPointerInside;

	private string curPageName;

	private void Start()
	{
		_tmpText = GetComponent<TMP_Text>();
	}

	private void Update()
	{
		if (!_isPointerInside || _tmpText == null || (_activeLinkIndex == -2 && !string.IsNullOrEmpty(curPageName) && UIManager.IsPageShowed(curPageName)))
		{
			return;
		}
		int num = TMP_TextUtilities.FindIntersectingLink(_tmpText, Input.mousePosition, CameraManager.uiCamera);
		if (num != _activeLinkIndex)
		{
			if (_activeLinkIndex >= 0 && !string.IsNullOrEmpty(curPageName))
			{
				UIManager.Close(curPageName);
				curPageName = null;
			}
			_activeLinkIndex = num;
			if (num != -1)
			{
				TMP_LinkInfo tMP_LinkInfo = _tmpText.textInfo.linkInfo[num];
				HandleHover(tMP_LinkInfo.GetLinkID());
			}
		}
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (!(_tmpText == null))
		{
			int num = TMP_TextUtilities.FindIntersectingLink(_tmpText, eventData.position, CameraManager.uiCamera);
			if (num != -1)
			{
				TMP_LinkInfo tMP_LinkInfo = _tmpText.textInfo.linkInfo[num];
				_activeLinkIndex = -2;
				HandleClick(tMP_LinkInfo.GetLinkID());
			}
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		_isPointerInside = true;
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		_isPointerInside = false;
		if (_activeLinkIndex >= 0 && !string.IsNullOrEmpty(curPageName))
		{
			UIManager.Close(curPageName);
			curPageName = null;
		}
		_activeLinkIndex = -1;
	}

	private void OnDestroy()
	{
		_tmpText = null;
	}

	private void HandleHover(string path)
	{
		HandleStoryIntroduce(path);
	}

	private void HandleClick(string path)
	{
	}

	private bool HandleCommonIntroduce(string path)
	{
		if (!int.TryParse(path, out var result))
		{
			return false;
		}
		if (TDBaseTable<TDIntroductionTable, TDIntroduction, int>.GetInstance().GetTDIntroductions(result) != null)
		{
			curPageName = "pageCommonIntroduction";
			LuaUIOptions luaUIOptions = ClassManager.Get<LuaUIOptions>();
			luaUIOptions.table = LuaManager.GetLuaEnv().NewTable();
			luaUIOptions.table.Set("groupId", result);
			UIManager.Open(curPageName, luaUIOptions);
			return true;
		}
		return false;
	}

	private bool HandleStoryIntroduce(string path)
	{
		if (!path.StartsWith("story_") || !int.TryParse(path.Substring(6, path.Length - 6), out var result))
		{
			return false;
		}
		if (!(UIManager.GetPage("pageNameIntroduce") is PageNameIntroduce))
		{
			Debug.LogError("HandleStoryIntroduce:" + path);
			curPageName = "pageNameIntroduce";
			PageNameIntroOptions pageNameIntroOptions = ClassManager.Get<PageNameIntroOptions>();
			pageNameIntroOptions.introduceID = result;
			pageNameIntroOptions.posType = 1;
			pageNameIntroOptions.isHover = _activeLinkIndex >= 0;
			UIManager.Open(curPageName, pageNameIntroOptions);
		}
		return true;
	}
}
