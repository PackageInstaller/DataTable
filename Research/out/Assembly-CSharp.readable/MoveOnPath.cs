using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI.Extensions;

public class MoveOnPath : MonoBehaviour
{
	[Header("路径")]
	public UILineRenderer Path;

	[Header("移动时间")]
	[Range(0f, 10f)]
	public float Duration = 5f;

	[Header("从何时开始")]
	[Range(0f, 10f)]
	public float DurationStartAt;

	[Header("移动方向（True正向，False反向）")]
	public bool IsForward = true;

	[Header("是否循环播放")]
	public bool IsLoop = true;

	private float startAtNormalized;

	private int startP = 1;

	private float pieceProgress;

	private float allDis;

	private List<Vector2> points;

	private void OnEnable()
	{
		StartCoroutine(Go());
	}

	private IEnumerator Go()
	{
		while (IsLoop)
		{
			while (Path == null)
			{
				yield return null;
			}
			yield return new WaitForSeconds(0.2f);
			points.Clear();
			points.AddRange(Path.DrawingPoints);
			allDis = 0f;
			for (int i = 1; i < points.Count; i++)
			{
				if (points.IsIndexValid(i) && points.IsIndexValid(i - 1))
				{
					allDis += Vector2.Distance(points.get_Item(i - 1), points.get_Item(i));
				}
			}
			startAtNormalized = DurationStartAt / Duration;
			if (IsForward)
			{
				startP = 1;
				float num = 0f;
				for (int j = 1; j < points.Count; j++)
				{
					if (points.IsIndexValid(j) && points.IsIndexValid(j - 1))
					{
						Vector2 a = points.get_Item(j - 1);
						Vector2 b = points.get_Item(j);
						float num2 = Duration * Vector2.Distance(a, b) / allDis;
						num += num2;
						float num3 = num - num2;
						float num4 = num;
						float num5 = num3 / Duration;
						float num6 = num4 / Duration;
						if (startAtNormalized >= num5 && startAtNormalized < num6)
						{
							startP = j;
							pieceProgress = (DurationStartAt - num3) / (num4 - num3);
							break;
						}
					}
				}
				for (int k = startP; k < points.Count; k++)
				{
					if (points.IsIndexValid(k) && points.IsIndexValid(k - 1))
					{
						Vector2 begin = points.get_Item(k - 1);
						Vector2 end = points.get_Item(k);
						float dur = Duration * Vector2.Distance(begin, end) / allDis;
						transform.localPosition = Vector2.Lerp(begin, end, pieceProgress);
						while (pieceProgress < 1f)
						{
							pieceProgress += Time.deltaTime / dur;
							transform.localPosition = Vector2.Lerp(begin, end, pieceProgress);
							yield return null;
						}
						pieceProgress = 0f;
					}
				}
				continue;
			}
			startP = points.Count - 2;
			float num7 = 0f;
			for (int num8 = points.Count - 2; num8 >= 0; num8--)
			{
				if (points.IsIndexValid(num8) && points.IsIndexValid(num8 + 1))
				{
					Vector2 a2 = points.get_Item(num8 + 1);
					Vector2 b2 = points.get_Item(num8);
					float num9 = Duration * Vector2.Distance(a2, b2) / allDis;
					num7 += num9;
					float num10 = num7 - num9;
					float num11 = num7;
					float num12 = num10 / Duration;
					float num13 = num11 / Duration;
					if (startAtNormalized >= num12 && startAtNormalized < num13)
					{
						startP = num8;
						pieceProgress = (DurationStartAt - num10) / (num11 - num10);
						break;
					}
				}
			}
			for (int k = startP; k >= 0; k--)
			{
				if (points.IsIndexValid(k) && points.IsIndexValid(k + 1))
				{
					Vector2 end = points.get_Item(k + 1);
					Vector2 begin = points.get_Item(k);
					float dur = Duration * Vector2.Distance(end, begin) / allDis;
					transform.localPosition = Vector2.Lerp(end, begin, pieceProgress);
					while (pieceProgress < 1f)
					{
						pieceProgress += Time.deltaTime / dur;
						transform.localPosition = Vector2.Lerp(end, begin, pieceProgress);
						yield return null;
					}
					pieceProgress = 0f;
				}
			}
		}
	}
}
