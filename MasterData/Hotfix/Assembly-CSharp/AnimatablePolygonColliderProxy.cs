using System;
using UnityEngine;

[RequireComponent(typeof(PolygonCollider2D))]
public class AnimatablePolygonColliderProxy : MonoBehaviour
{
	[Header("顶点配置 - 最多支持8个顶点 - 且目前只支持Path0")]
	[SerializeField]
	private Vector2 point0;

	[SerializeField]
	private Vector2 point1;

	[SerializeField]
	private Vector2 point2;

	[SerializeField]
	private Vector2 point3;

	[SerializeField]
	private Vector2 point4;

	[SerializeField]
	private Vector2 point5;

	[SerializeField]
	private Vector2 point6;

	[SerializeField]
	private Vector2 point7;

	[Header("有效顶点数量（至少3个）")]
	[SerializeField]
	[Range(3f, 8f)]
	private int vertexCount = 4;

	private PolygonCollider2D EFKJFKIKAIN;

	[NonSerialized]
	private Vector2[] BJKBOAKGCGD;

	private void AMAALHBMMKO()
	{
		if (EFKJFKIKAIN == null)
		{
			EFKJFKIKAIN = GetComponent<PolygonCollider2D>();
		}
		Vector2[] path = EFKJFKIKAIN.GetPath(0);
		if (path.Length == 0)
		{
			Debug.LogWarning("PolygonCollider2D 没有顶点数据");
			return;
		}
		if (path.Length > 8)
		{
			Debug.LogWarning($"当前碰撞体有 {path.Length} 个顶点，但脚本最多支持 8 个。超出部分将被忽略。");
		}
		vertexCount = Mathf.Min(path.Length, 8);
		for (int i = 0; i < vertexCount; i++)
		{
			EDIEEOPCNLN(i, path[i]);
		}
		Debug.Log($"已同步 {vertexCount} 个顶点。现在可以在 Animation 窗口中为 point0~point{vertexCount - 1} 添加关键帧。");
	}

	private Vector2 GNGLOGNENCG(int JFDBEBMJNEE)
	{
		return JFDBEBMJNEE switch
		{
			0 => point0, 
			1 => point1, 
			2 => point2, 
			3 => point3, 
			4 => point4, 
			5 => point5, 
			6 => point6, 
			7 => point7, 
			_ => default, 
		};
	}

	private void Update()
	{
		IEMIKECIHGI();
	}

	private void EMKCBOAJJEJ()
	{
		if (EFKJFKIKAIN == null)
		{
			EFKJFKIKAIN = GetComponent<PolygonCollider2D>();
		}
		IEMIKECIHGI();
		Debug.Log("已将当前顶点应用到碰撞体");
	}

	private void Awake()
	{
		EFKJFKIKAIN = GetComponent<PolygonCollider2D>();
		IEMIKECIHGI();
	}

	private void IEMIKECIHGI()
	{
		if (!(EFKJFKIKAIN == null))
		{
			Vector2[] array = COGHEHMCHJP();
			if (array.Length >= 3)
			{
				EFKJFKIKAIN.SetPath(0, array);
			}
		}
	}

	private void EDIEEOPCNLN(int JFDBEBMJNEE, Vector2 IMBDBDFDNLH)
	{
		switch (JFDBEBMJNEE)
		{
		case 0:
			point0 = IMBDBDFDNLH;
			break;
		case 1:
			point1 = IMBDBDFDNLH;
			break;
		case 2:
			point2 = IMBDBDFDNLH;
			break;
		case 3:
			point3 = IMBDBDFDNLH;
			break;
		case 4:
			point4 = IMBDBDFDNLH;
			break;
		case 5:
			point5 = IMBDBDFDNLH;
			break;
		case 6:
			point6 = IMBDBDFDNLH;
			break;
		case 7:
			point7 = IMBDBDFDNLH;
			break;
		}
	}

	private Vector2[] COGHEHMCHJP()
	{
		if (BJKBOAKGCGD == null)
		{
			BJKBOAKGCGD = new Vector2[vertexCount];
		}
		for (int i = 0; i < vertexCount; i++)
		{
			BJKBOAKGCGD[i] = GNGLOGNENCG(i);
		}
		return BJKBOAKGCGD;
	}
}
