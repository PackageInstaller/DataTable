using UnityEngine;

public class TextImgColor : MonoBehaviour
{
	[Header("[选中前字体颜色]")]
	public Color BeforeSelected = new Color(1f, 1f, 1f, 1f);

	[Header("[选中后字体颜色]")]
	public Color AfterSelected = new Color(1f, 1f, 1f, 1f);

	[Header("[选中前图片颜色]")]
	public Color ImgBeforeSelected = new Color(1f, 1f, 1f, 1f);

	[Header("[选中后图片颜色]")]
	public Color ImgAfterSelected = new Color(1f, 1f, 1f, 1f);
}
