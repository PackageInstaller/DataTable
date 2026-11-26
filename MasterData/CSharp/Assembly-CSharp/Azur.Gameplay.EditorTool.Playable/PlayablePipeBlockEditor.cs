using System;
using UnityEngine;

namespace Azur.Gameplay.EditorTool.Playable;

public class PlayablePipeBlockEditor : MonoBehaviour
{
	[SerializeField]
	private EditorPipeBlockType blockType;

	[SerializeField]
	private int originRotateCount;

	[SerializeField]
	private int currentRotateCount;

	[SerializeField]
	public bool m_CanRotate;

	private EditorPipeBlock m_BlockData;

	private Transform m_TransformList;

	public void Rotate()
	{
		if (m_CanRotate)
		{
			transform.Rotate(0f, 0f, -90f);
			currentRotateCount++;
			currentRotateCount %= 4;
		}
	}

	public void Reset()
	{
		transform.localRotation = Quaternion.Euler(0f, 0f, -90 * originRotateCount);
		currentRotateCount = 0;
	}

	public int GetData()
	{
		return ((originRotateCount + currentRotateCount) % 4) | ((int)blockType << 2);
	}

	public void SetData(int data)
	{
		originRotateCount = data & 3;
		currentRotateCount = 0;
		blockType = (EditorPipeBlockType)(data >> 2);
	}

	public void SetData(int type, int originRotate, bool canRotate, Transform transformList)
	{
		originRotateCount = originRotate;
		currentRotateCount = 0;
		blockType = (EditorPipeBlockType)type;
		m_CanRotate = canRotate;
		m_TransformList = transformList;
		Instantiate(transformList);
		Reset();
	}

	public void Instantiate(Transform prefabList = null)
	{
		Transform transform = UnityEngine.Object.Instantiate(prefabList?.Find(Enum.GetName(typeof(EditorPipeBlockType), blockType)), base.transform);
		transform.rotation = Quaternion.identity;
		transform.localScale = Vector3.one;
		transform.localPosition = Vector3.zero;
	}
}
