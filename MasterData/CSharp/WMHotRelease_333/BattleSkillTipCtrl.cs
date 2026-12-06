using UnityEngine;
using UnityEngine.UI;

public abstract class BattleSkillTipCtrl : HotBehaviour
{
	public Text skillNameText;

	public RawImage face;

	public Transform content;

	private RectTransform _rectTransform;

	public const float HIDE_OFFSET = 350f;

	public const float SHOW_DURATION = 0.3f;

	public const float HIDE_DURATION = 0.2f;

	protected void Init()
	{
		_rectTransform = transform as RectTransform;
		_rectTransform.anchoredPosition3D = new Vector3(0f, 90f, 0f);
		gameObject.SetActive(value: false);
	}

	public void Show(BaseUnitCtrl unit, string skillName)
	{
	}

	protected abstract string GetFacePath(BaseUnitCtrl unit);

	protected abstract void SetFacePosAndScale(BaseUnitCtrl unit);

	private void OnSkillPerformEnd(int id, IParam param)
	{
		Hide();
	}

	protected abstract void Show();

	protected abstract void Hide();

	private void OnDestroy()
	{
	}
}
