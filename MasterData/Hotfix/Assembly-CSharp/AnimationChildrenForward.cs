using System.Collections.Generic;
using UnityEngine;

public class AnimationChildrenForward : MonoBehaviour
{
	public enum NGEDEMMLIEN
	{
		Forward,
		Up,
		nForward,
		nUp
	}

	[Range(0f, 1000f)]
	public float speed = 1f;

	public NGEDEMMLIEN moveDirection;

	private List<Transform> KLAHPBEBDBF = new List<Transform>();

	private float AHODKMPDNEP;

	private float HIDMHKCBMGC;

	private Vector3 BLHMFJMHLBI;

	private void Start()
	{
		KLAHPBEBDBF = new List<Transform>();
		Bounds bounds = default;
		bool flag = false;
		Bounds bounds2 = default;
		MeshRenderer[] componentsInChildren = base.transform.GetChild(0).GetComponentsInChildren<MeshRenderer>();
		foreach (MeshRenderer meshRenderer in componentsInChildren)
		{
			if (!flag)
			{
				bounds2 = meshRenderer.bounds;
				flag = true;
			}
			else
			{
				bounds2.Encapsulate(meshRenderer.bounds);
			}
		}
		flag = false;
		foreach (Transform item in base.transform)
		{
			KLAHPBEBDBF.Add(item);
			componentsInChildren = item.GetComponentsInChildren<MeshRenderer>();
			foreach (MeshRenderer meshRenderer2 in componentsInChildren)
			{
				if (!flag)
				{
					bounds = meshRenderer2.bounds;
					flag = true;
				}
				else
				{
					bounds.Encapsulate(meshRenderer2.bounds);
				}
			}
		}
		bounds.size -= bounds2.size * 0.1f;
		Vector2 vector;
		if (moveDirection == NGEDEMMLIEN.Forward || moveDirection == NGEDEMMLIEN.nForward)
		{
			vector = new Vector2(bounds.min.z, bounds.max.z);
			BLHMFJMHLBI = transform.forward;
			if (moveDirection != NGEDEMMLIEN.Forward)
			{
				BLHMFJMHLBI = -transform.forward;
			}
		}
		else
		{
			vector = new Vector2(bounds.min.y, bounds.max.y);
			BLHMFJMHLBI = transform.up;
			if (moveDirection != NGEDEMMLIEN.Up)
			{
				BLHMFJMHLBI = -transform.up;
			}
		}
		AHODKMPDNEP = vector.x;
		HIDMHKCBMGC = vector.y;
	}

	private void Update()
	{
		float num = Time.fixedDeltaTime * speed;
		foreach (Transform item in KLAHPBEBDBF)
		{
			item.Translate(item.InverseTransformDirection(BLHMFJMHLBI) * num);
			Vector3 localPosition = item.localPosition;
			switch (moveDirection)
			{
			case NGEDEMMLIEN.Forward:
				if (localPosition.z > HIDMHKCBMGC)
				{
					localPosition.z = AHODKMPDNEP + (localPosition.z - HIDMHKCBMGC);
				}
				break;
			case NGEDEMMLIEN.Up:
				if (localPosition.y > HIDMHKCBMGC)
				{
					localPosition.y = AHODKMPDNEP + (localPosition.y - HIDMHKCBMGC);
				}
				break;
			case NGEDEMMLIEN.nForward:
				if (localPosition.z < AHODKMPDNEP)
				{
					localPosition.z = HIDMHKCBMGC - (AHODKMPDNEP - localPosition.z);
				}
				break;
			case NGEDEMMLIEN.nUp:
				if (localPosition.y < AHODKMPDNEP)
				{
					localPosition.y = HIDMHKCBMGC - (AHODKMPDNEP - localPosition.y);
				}
				break;
			}
			item.localPosition = localPosition;
		}
	}
}
