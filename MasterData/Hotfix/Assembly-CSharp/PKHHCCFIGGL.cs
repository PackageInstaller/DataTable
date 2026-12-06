using System.Collections.Generic;
using CommonFrameWork;
using Unity.Mathematics;

public class PKHHCCFIGGL
{
	private int MCLPAOPJFOK;

	private int PBGJBDKGLDA;

	public uint BJHIGAPDGBP;

	public HashSet<PKHHCCFIGGL> CLCALKEHBOP;

	public HashSet<PKHHCCFIGGL> ADKHGECBJEB;

	private HashSet<PKHHCCFIGGL> JCJMIKMJIDN;

	public LJKBBEJFMPI AKFBPHIKGDJ => LKPKEOCIFAI.MDKIHBNFKCG.GetDataById(BJHIGAPDGBP);

	public PKHHCCFIGGL(uint IHCHOJFOAAJ)
	{
		BJHIGAPDGBP = IHCHOJFOAAJ;
		CLCALKEHBOP = new HashSet<PKHHCCFIGGL>();
		ADKHGECBJEB = new HashSet<PKHHCCFIGGL>();
	}

	public HashSet<PKHHCCFIGGL> ABALPCBLBFJ()
	{
		if (JCJMIKMJIDN == null)
		{
			HashSet<PKHHCCFIGGL> hashSet = new HashSet<PKHHCCFIGGL>();
			foreach (PKHHCCFIGGL item in CLCALKEHBOP)
			{
				foreach (PKHHCCFIGGL item2 in item.ADKHGECBJEB)
				{
					if (item2.BJHIGAPDGBP != BJHIGAPDGBP && item2.AKFBPHIKGDJ.PAPJDGEPNMB != 3)
					{
						hashSet.Add(item2);
					}
				}
			}
			JCJMIKMJIDN = hashSet;
		}
		return JCJMIKMJIDN;
	}

	public void LJKLKBMJIJN(PKHHCCFIGGL BHPNAHLMIHE)
	{
		ADKHGECBJEB.Add(BHPNAHLMIHE);
		BHPNAHLMIHE.CLCALKEHBOP.Add(this);
	}

	public string DHBAFFEJAFD()
	{
		return DKPKAKAEJLO.ODOGCFLNIEM(AKFBPHIKGDJ.ACFFDNHHDGH).ToString("yyyy/MM/dd");
	}

	public int EOEKOHBGMPO()
	{
		if (PBGJBDKGLDA > 0)
		{
			return PBGJBDKGLDA;
		}
		int num = 1;
		foreach (PKHHCCFIGGL item in CLCALKEHBOP)
		{
			if (AKFBPHIKGDJ.PAPJDGEPNMB != 7 && AKFBPHIKGDJ.PAPJDGEPNMB != 3 && DHBAFFEJAFD().Equals(item.DHBAFFEJAFD()))
			{
				num = math.max(num, item.EOEKOHBGMPO() + 1);
			}
		}
		PBGJBDKGLDA = num;
		return PBGJBDKGLDA;
	}

	public bool FNLGCMJABCJ()
	{
		return Singleton<DJPFBGFCPHG>.Instance.KDOMFABEJCI(BJHIGAPDGBP);
	}
}
