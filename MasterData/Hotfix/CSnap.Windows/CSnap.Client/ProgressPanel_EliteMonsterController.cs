using TMPro;
using UnityEngine;

namespace CSnap.Client;

public class ProgressPanel_EliteMonsterController : ProgressPanel_Controllers
{
	[Header("完成状态Logo")]
	public GameObject logo;

	[Header("剩余时间")]
	public TextMeshProUGUI time;

	public override void SetPosition(uint value)
	{
		float num = (float)value * 1f / 1000f;
		float num2 = 630f * num;
		GetComponent<RectTransform>().anchoredPosition = new Vector2(-315f + num2, -40f);
	}

	public override void SetFinish()
	{
		logo.SetActive(value: false);
	}

	public override void SetCurrent()
	{
	}
}
