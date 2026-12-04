using System.Text;
using CSnap.Core;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class AFKDebug : MonoSingleton<AFKDebug>
{
	public int fontSize = 25;

	public Color color = Color.green;

	public float width = 300f;

	private GUIStyle _guiStyle = new GUIStyle();

	private StringBuilder _sb = new StringBuilder();

	private PlayerDebugComponent _debugComp;

	private PlayerPropertyAvartarComponent _avatarComp;

	private void Start()
	{
		Entity localPlayerEntity = PawnUtil.GetLocalPlayerEntity(MonoSingleton<UIViewManager>.Instance.GetWorld());
		_debugComp = localPlayerEntity?.GetComponent<PlayerDebugComponent, Game>();
		_avatarComp = localPlayerEntity?.GetComponent<PlayerPropertyAvartarComponent, Game>();
		_guiStyle.stretchHeight = true;
	}

	private void OnGUI()
	{
		if (_avatarComp != null)
		{
			bool num = _debugComp?.gmStopAFK ?? false;
			bool flag = _avatarComp.AFKCheck == 0;
			string text;
			if (num)
			{
				text = "关闭";
			}
			else
			{
				text = (flag ? "开启" : "关闭");
			}
			string text2 = ((_debugComp == null) ? "None" : _debugComp.totalAFKTime.ToString());
			_sb.Clear();
			_sb.AppendLine("挂机检测：" + text + ",总时间：" + text2 + "秒");
			_guiStyle.fontSize = fontSize;
			_guiStyle.normal.textColor = color;
			_guiStyle.alignment = TextAnchor.UpperCenter;
			GUI.Label(new Rect(100f, Screen.height - 300, 300f, 40f), _sb.ToString(), _guiStyle);
		}
	}

	protected override void Dispose()
	{
	}
}
