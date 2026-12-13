using System.Collections.Generic;
using BlackJack.ProjectU.Common;
using UnityEngine;

public class movecatmulltest : MonoBehaviour
{
	public Transform startTrm;

	public Transform nextTrm;

	public Transform nextnextTrm;

	public float fMiddleRatio = 0.5f;

	public float fPreMiddleRatio = 0.2f;

	private Vector3 startPos;

	private Vector3 middlePos;

	private Vector3 middle1Pos;

	private Vector3 endPos;

	private Vector3 end1Pos;

	public List<Transform> mWaypoint = new List<Transform>();

	private List<Vector3> mWaypointVecs = new List<Vector3>();

	private List<Vector3[]> mCatmullList = new List<Vector3[]>();

	private const int segmentCount = 100;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void CopyVecs()
	{
		mWaypointVecs.Clear();
		foreach (Transform item in mWaypoint)
		{
			mWaypointVecs.Add(item.position);
		}
	}

	private void LoopCureve()
	{
		int i = 0;
		int num = 0;
		int num2 = 0;
		Vector3 vector = mWaypointVecs.get_Item(0);
		mCatmullList.Clear();
		for (; i < mWaypointVecs.Count; i++)
		{
			num = i + 1;
			num2 = num + 1;
			if (num < mWaypointVecs.Count)
			{
				Vector3 vector2 = default;
				vector2 = ((num2 != mWaypointVecs.Count) ? mWaypointVecs.get_Item(num2) : (2f * mWaypointVecs.get_Item(num) - mWaypointVecs.get_Item(i)));
				Vector3 vector3 = Vector3.Lerp(0.5f * (mWaypointVecs.get_Item(i) + vector2), mWaypointVecs.get_Item(num), fMiddleRatio);
				Vector3 vector4 = 0.5f * (mWaypointVecs.get_Item(i) + mWaypointVecs.get_Item(num));
				mCatmullList.Add(new Vector3[3] { vector, vector4, vector3 });
				vector = vector3;
			}
		}
	}

	private void ShowCurve()
	{
		Gizmos.color = Color.green;
		foreach (Vector3[] mCatmull in mCatmullList)
		{
			for (int i = 0; i < 100; i++)
			{
				Vector3 vector = CatmullRom._0024iqb(mCatmull, (float)i / 100f);
				Vector3 to = CatmullRom._0024iqb(mCatmull, (float)(i + 1) / 100f);
				Gizmos.DrawLine(vector, to);
			}
			Vector3[] array = mCatmull;
			for (int j = 0; j < array.Length; j++)
			{
				Gizmos.DrawSphere(array[j], 0.5f);
			}
		}
	}

	private void OnDrawGizmos()
	{
		CopyVecs();
		LoopCureve();
		ShowCurve();
	}

	private void Calc()
	{
		startPos = startTrm.position;
		Vector3 position = nextTrm.position;
		Vector3 vector = (end1Pos = nextnextTrm.position);
		Vector3 vector2 = 0.5f * (startPos + vector);
		endPos = Vector3.Lerp(vector2, position, fMiddleRatio);
		Vector3 a = 0.5f * (startPos + position);
		middlePos = Vector3.Lerp(a, vector2, fPreMiddleRatio);
		Vector3 a2 = 0.5f * (position + vector);
		middle1Pos = Vector3.Lerp(a2, vector2, fPreMiddleRatio);
	}

	private void OnDrawGizmos1()
	{
		Calc();
		Gizmos.color = Color.green;
		Vector3[] array = new Vector3[3] { startPos, middlePos, endPos };
		for (int i = 0; i < 100; i++)
		{
			Vector3 vector = CatmullRom._0024iqb(array, (float)i / 100f);
			Vector3 to = CatmullRom._0024iqb(array, (float)(i + 1) / 100f);
			Gizmos.DrawLine(vector, to);
		}
		Gizmos.color = Color.red;
		Vector3[] array2 = new Vector3[3] { endPos, middle1Pos, end1Pos };
		for (int j = 0; j < 100; j++)
		{
			Vector3 vector2 = CatmullRom._0024iqb(array2, (float)j / 100f);
			Vector3 to2 = CatmullRom._0024iqb(array2, (float)(j + 1) / 100f);
			Gizmos.DrawLine(vector2, to2);
		}
	}
}
