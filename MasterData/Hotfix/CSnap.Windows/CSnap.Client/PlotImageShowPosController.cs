using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class PlotImageShowPosController : MonoBehaviour
{
	[Header("当前组件用于的位置显示")]
	public ECompShowPos CompShowPos;

	[Header("当前组件用到的角色立绘显示")]
	public Image CharacterPortrait;

	[Header("当前组件用到的角色名字")]
	public UITextMeshPro CharacterName;

	[Header("当前组件用到的文本内容")]
	public UITextMeshPro Content;
}
