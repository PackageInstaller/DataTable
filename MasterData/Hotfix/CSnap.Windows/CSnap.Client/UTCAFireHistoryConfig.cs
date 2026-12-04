using UnityEngine;

namespace CSnap.Client;

public class UTCAFireHistoryConfig : UTCABaseConfig
{
	[Header("动画CanvasGroup")]
	public CanvasGroup animCG;

	[Header("动画持续时长")]
	public float StopTime = 2f;

	[Header("动画速率")]
	public float Speed = 1f;

	[Header("低弹药比率（1为满弹药）")]
	public float LowAmmoPercent = 0.2f;

	[Header("远距离分界值")]
	public float HighDistance = 30f;

	[Header("连续x发远距离才触发(最大20)")]
	public int HighDistanceAmount = 2;

	[Header("高散发分界值")]
	public float HighSpread = 0.05f;

	[Header("连续x发高散发才触发(最大20)")]
	public int HighSpreadAmount = 2;

	[Header("换弹中CanvasGroup")]
	public CanvasGroup reloadCanvasGroup;

	[Header("低弹药CanvasGroup")]
	public CanvasGroup lowAmmoCanvasGroup;

	[Header("远距离CanvasGroup")]
	public CanvasGroup highDistanceCanvasGroup;

	[Header("高散发CanvasGroup")]
	public CanvasGroup highSpreadCanvasGroup;

	[Header("换弹中TextMeshPro")]
	public UITextMeshPro reloadText;

	[Header("低弹药TextMeshPro")]
	public UITextMeshPro lowAmmoText;

	[Header("远距离TextMeshPro")]
	public UITextMeshPro highDistanceText;

	[Header("高散发TextMeshPro")]
	public UITextMeshPro highSpreadText;

	[Header("换弹中多语言字符串id")]
	public ulong reloadTextID;

	[Header("低弹药多语言字符串id")]
	public ulong lowAmmoTextID;

	[Header("远距离多语言字符串id")]
	public ulong highDistanceTextID;

	[Header("高散发多语言字符串id")]
	public ulong highSpreadTextID;
}
