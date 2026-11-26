namespace AzurEngine.Streamix.Debug;

public interface IStreamixDebugPanel
{
	string PanelId { get; }

	string DisplayName { get; }

	bool Visible { get; set; }

	void CollectData();

	void DrawPanel();
}
