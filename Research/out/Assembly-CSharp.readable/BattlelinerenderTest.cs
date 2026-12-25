using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Utility;
using UnityEngine;

public class BattlelinerenderTest : MonoBehaviour
{
	public Transform mStart;

	public Transform mEnd;

	public int miSmooth = 10;

	public float mfH = 3f;

	public BattleLineRender mBattlelinerender;

	private void Start()
	{
		mBattlelinerender = GetComponent<BattleLineRender>();
		TestEncode();
	}

	private void TestEncode()
	{
		for (int i = 0; i < 255; i++)
		{
			int num = Random.Range(0, 255);
			int num2 = CommonUtility.EncodeChar(num);
			int num3 = CommonUtility.DecodeChar(num2);
			if (num3 == num)
			{
				Debug.Log($"{num}  {num2}  {num3} OK!");
			}
			else
			{
				Debug.LogError($"{num}  {num2}  {num3} Fail!");
			}
		}
	}

	private void Update()
	{
		if (mBattlelinerender != null && mStart != null && mEnd != null)
		{
			mBattlelinerender.SetLinePosition(mStart.position, mEnd.position, mfH);
			mBattlelinerender.SetLineRenderer(miSmooth);
		}
	}
}
