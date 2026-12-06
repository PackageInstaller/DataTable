using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

public class Experience : MonoBehaviour
{
	public int exp = 10;

	public List<Vector3> wayPoint = new List<Vector3>();

	private List<Vector3> PLBJLNMMDCI = new List<Vector3>();

	private Transform CAMPELKPAMJ;

	private Transform IEELGIJIDAL;

	[Header("曲线上点的个数")]
	public int calculateTime = 10;

	public float jumpSpeed = 5f;

	public float fallSpeed = 5f;

	public float moveInterval = 0.02f;

	private float FPBLDEELLAG;

	public float jumpDistance = 1f;

	public float fallDistance = 1f;

	public float currentDistance;

	public bool isMove;

	public bool isJumpCompleted;

	public bool isFallCompeleted = true;

	public bool isCalculated;

	public bool isUse;

	public Vector3 trans;

	private bool EBHIJEBDJJP;

	private int LMOJOLOLOCJ = 1;

	public void FDEGHEBEOJO()
	{
		wayPoint.Add(transform.position);
		Vector3 item = new Vector3(transform.position.x + Random.Range(-0.5f, 0.5f), transform.position.y + Random.Range(-0.5f, 0.5f), 0f);
		wayPoint.Add(item);
		wayPoint.Add(IEELGIJIDAL.position);
		IELEPFCKFBP();
		isCalculated = true;
	}

	private void Awake()
	{
		CAMPELKPAMJ = transform.Find("ExpEffect");
	}

	private void OnEnable()
	{
		EBHIJEBDJJP = false;
	}

	public void MLCBIPNBJLE(Transform IEELGIJIDAL)
	{
		isFallCompeleted = true;
		if (!isMove)
		{
			this.IEELGIJIDAL = IEELGIJIDAL;
		}
	}

	private void OnDisable()
	{
		LMOJOLOLOCJ = 1;
		FPBLDEELLAG = 0f;
		wayPoint.Clear();
		PLBJLNMMDCI.Clear();
		currentDistance = 0f;
		isMove = false;
		isJumpCompleted = false;
		IEELGIJIDAL = null;
		isCalculated = false;
		isUse = false;
	}

	private void IELEPFCKFBP()
	{
		PLBJLNMMDCI = new List<Vector3>();
		for (int i = 0; i < calculateTime; i++)
		{
			Vector3 a = Vector3.Lerp(wayPoint.get_Item(0), wayPoint.get_Item(1), (float)i / (float)calculateTime);
			Vector3 b = Vector3.Lerp(wayPoint.get_Item(1), wayPoint.get_Item(2), (float)i / (float)calculateTime);
			Vector3 item = Vector3.Lerp(a, b, (float)i / (float)calculateTime);
			PLBJLNMMDCI.Add(item);
		}
		isMove = true;
	}

	private void Update()
	{
		if (Singleton<IAEHKHOJJGL>.Instance.IIIDFOGAPEP() || Singleton<IAEHKHOJJGL>.Instance.HIKOFGJBMLK)
		{
			return;
		}
		if (!isJumpCompleted)
		{
			trans = Vector3.up * Time.deltaTime * jumpSpeed;
			transform.Translate(trans);
			currentDistance += trans.magnitude;
			if (currentDistance >= jumpDistance)
			{
				currentDistance = 0f;
				isJumpCompleted = true;
			}
			isFallCompeleted = false;
			return;
		}
		if (!isFallCompeleted && !isMove)
		{
			trans = Vector3.down * Time.deltaTime * fallSpeed;
			transform.Translate(trans);
			currentDistance += trans.magnitude;
			if (currentDistance >= fallDistance)
			{
				isFallCompeleted = true;
			}
		}
		if (IEELGIJIDAL != null && !isCalculated)
		{
			FDEGHEBEOJO();
		}
		if (wayPoint.Count == 0)
		{
			return;
		}
		FPBLDEELLAG += Time.deltaTime;
		if (FPBLDEELLAG > moveInterval && !EBHIJEBDJJP)
		{
			FPBLDEELLAG = 0f;
			if (LMOJOLOLOCJ == calculateTime - 1)
			{
				PLBJLNMMDCI.set_Item(LMOJOLOLOCJ, IEELGIJIDAL.position);
			}
			transform.localPosition = Vector3.Lerp(PLBJLNMMDCI.get_Item(LMOJOLOLOCJ - 1), PLBJLNMMDCI.get_Item(LMOJOLOLOCJ), 1f);
			LMOJOLOLOCJ++;
			if (LMOJOLOLOCJ >= PLBJLNMMDCI.Count && !Singleton<IAEHKHOJJGL>.Instance.HIKOFGJBMLK)
			{
				SingleTon<PlayerComponents>.IMEHFOJFKKB.JAJFNHGFEDC();
				EBHIJEBDJJP = true;
				PoolManager.IMEHFOJFKKB.JFICENFDKPJ(GetComponent<PoolObject>());
			}
		}
	}
}
