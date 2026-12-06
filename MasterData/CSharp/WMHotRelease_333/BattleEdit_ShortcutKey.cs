using UnityEngine;
using UnityEngine.UI;

public class BattleEdit_ShortcutKey : HotBehaviour
{
	private BattleEditScene.EditType _editType;

	public GameObject shortcutKeyTip;

	public Image imgQ;

	public Image imgZ;

	public Image imgW;

	public Image imgA;

	public Image imgS;

	public Image imgD;

	public Image imgCtrlA;

	private float speed = 15f;

	public void Init(BattleEditScene.EditType type)
	{
		_editType = type;
		shortcutKeyTip.SetActive(type == BattleEditScene.EditType.Art);
	}

	public override void Update()
	{
		RevertColor();
		if (Input.GetKeyDown(KeyCode.Q) && _editType == BattleEditScene.EditType.Art)
		{
			BattleEditScene.inst.OnClickFeedbackSwitch();
		}
		if (Input.GetKeyDown(KeyCode.Z))
		{
			BattleEditScene.inst.OnClickBackout();
		}
		if (Input.GetKey(KeyCode.LeftControl) && Input.GetKeyDown(KeyCode.A) && _editType == BattleEditScene.EditType.Art)
		{
			BattleEditScene.inst.OnClickSelectAll();
			SwitchColor(KeyCode.A, imgCtrlA);
		}
		if (!Input.GetKey(KeyCode.LeftControl))
		{
			CameraMoveCtrl();
			SwitchColor(KeyCode.Q, imgQ);
			SwitchColor(KeyCode.Z, imgZ);
			SwitchColor(KeyCode.W, imgW);
			SwitchColor(KeyCode.A, imgA);
			SwitchColor(KeyCode.S, imgS);
			SwitchColor(KeyCode.D, imgD);
		}
	}

	private void SwitchColor(KeyCode keyCode, Image img)
	{
		if (Input.GetKey(keyCode))
		{
			img.color = Color.green;
		}
	}

	private void RevertColor()
	{
		imgQ.color = Color.white;
		imgZ.color = Color.white;
		imgW.color = Color.white;
		imgA.color = Color.white;
		imgS.color = Color.white;
		imgD.color = Color.white;
		imgCtrlA.color = Color.white;
	}

	private void CameraMoveCtrl()
	{
		if (_editType == BattleEditScene.EditType.Art)
		{
			float num = 1f;
			if (Input.GetKey(KeyCode.LeftShift))
			{
				num = 3f;
			}
			if (Input.GetKey(KeyCode.W))
			{
				GameCamera.inst.transform.position += GameCamera.inst.transform.forward * Time.deltaTime * speed * num;
			}
			else if (Input.GetKey(KeyCode.S))
			{
				GameCamera.inst.transform.position -= GameCamera.inst.transform.forward * Time.deltaTime * speed * num;
			}
			else if (Input.GetKey(KeyCode.A))
			{
				GameCamera.inst.transform.position -= GameCamera.inst.transform.right * Time.deltaTime * speed * num;
			}
			else if (Input.GetKey(KeyCode.D))
			{
				GameCamera.inst.transform.position += GameCamera.inst.transform.right * Time.deltaTime * speed * num;
			}
		}
	}
}
