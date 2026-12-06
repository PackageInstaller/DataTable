using CommonFrameWork;
using UnityEngine;

namespace MiniGames.Motorcycle;

public class MotorcycleRoadItem : MonoBehaviour
{
	public uint resourceId;

	public CABFBFIIAEI propData;

	private bool DCGDECLHPFD;

	private Character IEELGIJIDAL;

	private float PCNLCICFKLL = 100f;

	private bool GDILAMECMND;

	private Transform OGMFEEPAGHF;

	private Transform HLJBPNBAJAF;

	private Transform KPOLBEMDDOK;

	private bool OKJHILDNKGJ;

	private float GNHPMOOGFCC;

	private float GNBIJIFPGOH = 2f;

	private bool BDMIEGHLJFN = true;

	public void LPGHBBNLIFA(uint LHEJKNAMILE)
	{
		resourceId = LHEJKNAMILE;
		propData = LKPKEOCIFAI.NGMIHLKFBEP.GetDataById(LHEJKNAMILE);
		gameObject.name = $"Prop-{propData.IHCHOJFOAAJ}";
	}

	private void Awake()
	{
		Transform[] array = new Transform[transform.childCount];
		GDILAMECMND = array.Length >= 3;
		if (!GDILAMECMND)
		{
			return;
		}
		for (int i = 0; i < transform.childCount; i++)
		{
			array[i] = transform.GetChild(i);
			array[i].KJKHOEOBEPE(JLDANEKNAAH: false);
			switch (i)
			{
			case 0:
				OGMFEEPAGHF = array[i];
				break;
			case 1:
				HLJBPNBAJAF = array[i];
				break;
			case 2:
				KPOLBEMDDOK = array[i];
				break;
			}
		}
	}

	private void Update()
	{
		if (OKJHILDNKGJ)
		{
			transform.position = IEELGIJIDAL.characterBindInfo.IJGEMIGBEFA().position;
			if (MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.curGameTime - GNHPMOOGFCC >= GNBIJIFPGOH)
			{
				OKJHILDNKGJ = false;
				gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
				Reset();
			}
			return;
		}
		if (DCGDECLHPFD && IEELGIJIDAL != null)
		{
			transform.position = Vector3.MoveTowards(transform.position, IEELGIJIDAL.transform.position, PCNLCICFKLL * Time.deltaTime);
			if (Vector3.Distance(transform.position, IEELGIJIDAL.transform.position) < 0.1f)
			{
				(IEELGIJIDAL as Player)?.GABKHJBMAGA(resourceId);
				if (GDILAMECMND)
				{
					OGMFEEPAGHF.KJKHOEOBEPE(JLDANEKNAAH: false);
					HLJBPNBAJAF.KJKHOEOBEPE(JLDANEKNAAH: true);
					KPOLBEMDDOK.KJKHOEOBEPE(JLDANEKNAAH: true);
					OKJHILDNKGJ = true;
					GNHPMOOGFCC = MonoSingleton<MotorcycleGameManager>.IMEHFOJFKKB.curGameTime;
				}
				else
				{
					gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
					Reset();
				}
			}
		}
		if (propData.KAMKMABBHKA == 1)
		{
			if ((double)transform.localPosition.x < propData.OMMOANBDKGN[0])
			{
				BDMIEGHLJFN = false;
			}
			if ((double)transform.localPosition.x > propData.OMMOANBDKGN[1])
			{
				BDMIEGHLJFN = true;
			}
			float num = (float)propData.CMANGIJMOKN;
			if (BDMIEGHLJFN)
			{
				num = 0f - num;
			}
			transform.localPosition += Vector3.right * num * Time.deltaTime;
		}
	}

	public void MMIEGEIHKCB(Character KNKKOKLLMCC)
	{
		if (!DCGDECLHPFD)
		{
			DCGDECLHPFD = true;
			IEELGIJIDAL = KNKKOKLLMCC;
			if (GDILAMECMND)
			{
				OGMFEEPAGHF.KJKHOEOBEPE(JLDANEKNAAH: true);
				HLJBPNBAJAF.KJKHOEOBEPE(JLDANEKNAAH: false);
				KPOLBEMDDOK.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}
	}

	public void Reset()
	{
		DCGDECLHPFD = false;
		IEELGIJIDAL = null;
		OKJHILDNKGJ = false;
		if (GDILAMECMND)
		{
			OGMFEEPAGHF.KJKHOEOBEPE(JLDANEKNAAH: true);
			HLJBPNBAJAF.KJKHOEOBEPE(JLDANEKNAAH: false);
			KPOLBEMDDOK.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		BDMIEGHLJFN = true;
	}
}
