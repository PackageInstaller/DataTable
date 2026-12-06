using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BezierController : MonoBehaviour
{
	[Header("首尾消失距离")]
	[Range(0f, 0.5f)]
	[SerializeField]
	private float leftDis = 0.05f;

	[SerializeField]
	[Range(0.5f, 1f)]
	private float rightDis = 0.95f;

	[Header("控制鼠标拖动物体速度")]
	[SerializeField]
	private float speed = 1f;

	[Header("物体容器")]
	public Transform content;

	private LineRenderer ODKPJDPIGOE;

	[Header("图片精灵列表，贝塞尔曲线点位")]
	public List<Sprite> spriteList;

	public List<Vector3> bezierPointList;

	[Header("自定义效果 By Bob")]
	public float addTofirst = -0.15f;

	public float minScale = 1.2f;

	public float maxMul = 1.5f;

	public float autoPixelSpeedX = 0.2f;

	private Vector2 HIBJHKBGELE;

	private Vector2 AELCKMIIFFC;

	private float AOFECNJHCOJ;

	private float GBNJONLEBCD;

	private int AFAIAHOHDHJ = -1;

	private void ELMIIDEIPMC(Vector2 HIBJHKBGELE, CarouselItem BPNAMLNEDMJ)
	{
		float num = HIBJHKBGELE.x * speed * Time.deltaTime / (float)Screen.width;
		BPNAMLNEDMJ.FGOFPDJENEA += num;
		if (BPNAMLNEDMJ.FGOFPDJENEA >= 1f)
		{
			BPNAMLNEDMJ.FGOFPDJENEA %= 1f;
			DCGKBKCBBCI(1, BPNAMLNEDMJ);
		}
		if (BPNAMLNEDMJ.FGOFPDJENEA <= 0f)
		{
			float f = BPNAMLNEDMJ.FGOFPDJENEA % 1f;
			BPNAMLNEDMJ.FGOFPDJENEA = rightDis - Mathf.Abs(f);
		}
		Vector3 anchoredPosition3D = IELEPFCKFBP.FAMHIPPCGLH(bezierPointList, BPNAMLNEDMJ.FGOFPDJENEA);
		RectTransform component = BPNAMLNEDMJ.GetComponent<RectTransform>();
		component.anchoredPosition3D = anchoredPosition3D;
		JJKAJKAJPHJ(BPNAMLNEDMJ, component);
	}

	private void Start()
	{
		ODKPJDPIGOE = GetComponent<LineRenderer>();
		ODKPJDPIGOE.positionCount = 100;
		BCMGLEJMOKJ();
	}

	public void BCMGLEJMOKJ()
	{
		float num = Mathf.Abs(rightDis - leftDis) / (float)content.childCount;
		for (int i = 0; i < content.childCount; i++)
		{
			CarouselItem component = content.GetChild(i).GetComponent<CarouselItem>();
			component.FGOFPDJENEA = leftDis + (float)i * num;
			component.FGOFPDJENEA += addTofirst;
			if (component.FGOFPDJENEA > 1f)
			{
				component.FGOFPDJENEA--;
			}
			Vector3 anchoredPosition3D = IELEPFCKFBP.FAMHIPPCGLH(bezierPointList, component.FGOFPDJENEA);
			RectTransform component2 = component.GetComponent<RectTransform>();
			component2.anchoredPosition3D = anchoredPosition3D;
			JJKAJKAJPHJ(component, component2);
			DCGKBKCBBCI(1, component);
		}
	}

	private void DCGKBKCBBCI(int ACCPPFCJFKG, CarouselItem OIAPNLFMIFI)
	{
		if (ACCPPFCJFKG > 0)
		{
			AFAIAHOHDHJ++;
			if (AFAIAHOHDHJ > spriteList.Count - 1)
			{
				AFAIAHOHDHJ = 0;
			}
		}
		if (ACCPPFCJFKG < 0)
		{
			AFAIAHOHDHJ--;
			if (AFAIAHOHDHJ < 0)
			{
				AFAIAHOHDHJ = spriteList.Count - 1;
			}
		}
		OIAPNLFMIFI.EGLJGOFGGEE(spriteList.get_Item(AFAIAHOHDHJ));
	}

	private void INGEBNIELDF()
	{
		for (int i = 1; i < ODKPJDPIGOE.positionCount + 1; i++)
		{
			Vector3 position = IELEPFCKFBP.FAMHIPPCGLH(bezierPointList, (float)i * 0.01f);
			ODKPJDPIGOE.SetPosition(i - 1, position);
		}
	}

	public void JJKAJKAJPHJ(CarouselItem BPNAMLNEDMJ, RectTransform AJCPPGBMDJO)
	{
		if (BPNAMLNEDMJ.FGOFPDJENEA < 0.25f || BPNAMLNEDMJ.FGOFPDJENEA > 0.75f)
		{
			AOFECNJHCOJ = 1f;
		}
		else
		{
			AOFECNJHCOJ = maxMul - Mathf.Abs(BPNAMLNEDMJ.FGOFPDJENEA - 0.5f) * 2f;
		}
		AJCPPGBMDJO.localScale = Vector3.one * minScale * AOFECNJHCOJ;
		GBNJONLEBCD = (maxMul - 1f) * 2f * (AOFECNJHCOJ - 1f) + 0.5f;
		Image component = BPNAMLNEDMJ.gameObject.GetComponent<Image>();
		Color color = (AJCPPGBMDJO.GetChild(0).GetComponent<Image>().color = new Color(GBNJONLEBCD, GBNJONLEBCD, GBNJONLEBCD, 1f));
		component.color = color;
	}

	private void Update()
	{
		INGEBNIELDF();
		if (Input.GetKey(KeyCode.I))
		{
			BCMGLEJMOKJ();
		}
		if (GFInput.GetMouseButtonDown(0))
		{
			AELCKMIIFFC = GFInput.mousePosition;
		}
		if (GFInput.GetMouseButton(0))
		{
			HIBJHKBGELE = new Vector2(GFInput.mousePosition.x - AELCKMIIFFC.x, GFInput.mousePosition.y - AELCKMIIFFC.y);
		}
		else
		{
			HIBJHKBGELE = new Vector2(autoPixelSpeedX, 0f);
		}
		for (int i = 0; i < content.childCount; i++)
		{
			CarouselItem component = content.GetChild(i).GetComponent<CarouselItem>();
			ELMIIDEIPMC(HIBJHKBGELE, component);
			RectTransform component2 = component.GetComponent<RectTransform>();
			JJKAJKAJPHJ(component, component2);
		}
		AELCKMIIFFC = GFInput.mousePosition;
	}
}
