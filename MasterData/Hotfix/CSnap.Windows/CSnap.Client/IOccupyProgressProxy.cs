namespace CSnap.Client;

public interface IOccupyProgressProxy
{
	bool OnOpen(OverheatBarPanelController _panelController, InteractOccupyUIParamData _openData);

	void OnClose();

	bool OnUpdate();
}
