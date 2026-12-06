using System.Threading.Tasks;
using CommonFrameWork;
using UnityEngine;

public struct JHEICOLONDI<T> where T : Object
{
	public string LJOKKHADJFE;

	public T GMBKEIFHFIC;

	public bool NKLKCJCOOIE;

	public bool FIJHLJOOPKB;

	private bool IHEKCGGONFF;

	private bool DHBGLLGMPDB;

	private Task<T> MJIGMIMCCDK;

	public static global::JHEICOLONDI<T> CPHAJOBJLKL(string LJOKKHADJFE, T PDPDNNHGBML, bool FIJHLJOOPKB)
	{
		return new global::JHEICOLONDI<T>
		{
			LJOKKHADJFE = LJOKKHADJFE,
			NKLKCJCOOIE = false,
			GMBKEIFHFIC = PDPDNNHGBML,
			FIJHLJOOPKB = FIJHLJOOPKB
		};
	}

	public bool FFLPOHGNOJL()
	{
		return null != GMBKEIFHFIC;
	}

	public void GCOIBHGFMOC()
	{
		IHEKCGGONFF = true;
		if ((bool)GMBKEIFHFIC)
		{
			if (!FIJHLJOOPKB)
			{
				Object.Destroy(GMBKEIFHFIC);
			}
			else
			{
				Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(GMBKEIFHFIC);
			}
		}
	}

	public Task<T> KBGMEINNGHJ(bool IOMHLPMLHKG = false)
	{
		return KBGMEINNGHJ(LJOKKHADJFE, IOMHLPMLHKG);
	}

	public bool MFIMBLMDIDB()
	{
		if (DHBGLLGMPDB || !(null == GMBKEIFHFIC))
		{
			return IHEKCGGONFF;
		}
		return true;
	}

	public Task<T> DNDJLPBBABH()
	{
		if (GMBKEIFHFIC != null)
		{
			return Task.FromResult(GMBKEIFHFIC);
		}
		if (DHBGLLGMPDB && MJIGMIMCCDK != null)
		{
			return MJIGMIMCCDK;
		}
		return null;
	}

	public async Task<T> KBGMEINNGHJ(string LJOKKHADJFE, bool IOMHLPMLHKG = false)
	{
		this.LJOKKHADJFE = LJOKKHADJFE;
		IHEKCGGONFF = false;
		if (DHBGLLGMPDB && MJIGMIMCCDK != null)
		{
			return await MJIGMIMCCDK;
		}
		DHBGLLGMPDB = true;
		FIJHLJOOPKB = !IOMHLPMLHKG;
		MJIGMIMCCDK = global::AFNADKOMHBA<T>.HKLHANAMGJN().HOHODDAMJKK(LJOKKHADJFE);
		try
		{
			GMBKEIFHFIC = await MJIGMIMCCDK;
			if (IHEKCGGONFF)
			{
				GCOIBHGFMOC();
				GMBKEIFHFIC = null;
			}
			return GMBKEIFHFIC;
		}
		finally
		{
			MJIGMIMCCDK = null;
			DHBGLLGMPDB = false;
		}
	}
}
