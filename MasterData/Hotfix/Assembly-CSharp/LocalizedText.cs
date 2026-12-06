using LogEngine;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Text))]
public class LocalizedText : MonoBehaviour
{
	[SerializeField]
	private int hintId;

	[Header("活动替换文本标记，UI无视这个字段")]
	public bool needChange = true;

	[KLHOELNDKEP]
	public int JAIKGBBLLNO => hintId;

	public void Awake()
	{
		if (!needChange)
		{
			return;
		}
		Text component = GetComponent<Text>();
		if ((bool)component && hintId > 0)
		{
			LJKAONNAMOB lJKAONNAMOB = LKPKEOCIFAI.FJHELPGOLFH(hintId);
			if (lJKAONNAMOB == null)
			{
				LoggerHelper.Error($"Hind表中没有找到对应hintId: {hintId}");
			}
			else
			{
				component.text = JPKBLHJDOAI.MEKONCAOKFG(lJKAONNAMOB.EIMFKKINHMG);
			}
		}
	}
}
