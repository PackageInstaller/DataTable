namespace CSnap.Client;

public class BulletSetPanel : LobbyBasePanelController
{
	private MonoBulletSetPanel monoData;

	private string bulletId;

	protected override void OnUpdate()
	{
		if (monoData != null)
		{
			if (BulletGmInfo.BulletID != 0)
			{
				monoData.txtcurrentBulletId.text = BulletGmInfo.BulletID.ToString();
			}
			else
			{
				monoData.txtcurrentBulletId.text = BulletGmInfo.BulletID.ToString();
			}
		}
	}

	protected override void OnOpen()
	{
		AddUpdate();
	}

	protected override void OnClose()
	{
		RemoveUpdate();
	}

	public void InputValueChanged(string str)
	{
		bulletId = str;
	}

	public void SetBulletId()
	{
		BulletGmInfo.BulletID = int.Parse(bulletId);
	}

	public void ClearBulletId()
	{
		bulletId = "";
		monoData.inputbulletId.text = "";
		BulletGmInfo.BulletID = 0;
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = gameObject.GetComponent<MonoBulletSetPanel>();
		}
	}

	protected override void AddListeners()
	{
		monoData.inputbulletId.onValueChanged.AddListener(InputValueChanged);
		monoData.btnsetBulletId.onClick.AddListener(SetBulletId);
		monoData.btnclearBulletId.onClick.AddListener(ClearBulletId);
	}

	protected override void RemoveListeners()
	{
		monoData.inputbulletId.onValueChanged.RemoveListener(InputValueChanged);
		monoData.btnsetBulletId.onClick.RemoveListener(SetBulletId);
		monoData.btnclearBulletId.onClick.RemoveListener(ClearBulletId);
	}
}
