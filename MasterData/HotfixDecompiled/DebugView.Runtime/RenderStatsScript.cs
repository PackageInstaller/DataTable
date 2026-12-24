public class RenderStatsScript : MonoBehaviour
{
	private string statsText;

	private ProfilerRecorder setPassCallsRecorder;

	private ProfilerRecorder drawCallsRecorder;

	private ProfilerRecorder totalBatchesCount;

	private ProfilerRecorder triangleRecorder;

	private ProfilerRecorder verticesRecorder;

	private ProfilerRecorder shadowCasterRecorder;

	private bool showRenderStat;

	private float cooldonw = 0.2f;

	private float lastPressedTime;

	private void OnEnable()
	{
		setPassCallsRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "SetPass Calls Count");
		drawCallsRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count");
		totalBatchesCount = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Total Batches Count");
		verticesRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Vertices Count");
		triangleRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Triangles Count");
		shadowCasterRecorder = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Shadow Casters Count\t");
	}

	private void OnDisable()
	{
		setPassCallsRecorder.Dispose();
		drawCallsRecorder.Dispose();
		verticesRecorder.Dispose();
	}

	private void Update()
	{
		Keyboard current = Keyboard.current;
		if (current != null && current.rKey.isPressed && Time.time - lastPressedTime > cooldonw)
		{
			showRenderStat = !showRenderStat;
			lastPressedTime = Time.time;
		}
		if (showRenderStat)
		{
			StringBuilder stringBuilder = new StringBuilder(500);
			if (setPassCallsRecorder.Valid)
			{
				stringBuilder.AppendLine($"SetPass Calls: {setPassCallsRecorder.LastValue}");
			}
			if (drawCallsRecorder.Valid)
			{
				stringBuilder.AppendLine($"Draw Calls: {drawCallsRecorder.LastValue}");
			}
			if (totalBatchesCount.Valid)
			{
				stringBuilder.AppendLine($"Total Batches Count: {totalBatchesCount.LastValue}");
			}
			if (verticesRecorder.Valid)
			{
				stringBuilder.AppendLine($"Vertices: {verticesRecorder.LastValue}");
			}
			if (triangleRecorder.Valid)
			{
				stringBuilder.AppendLine($"Triangles: {triangleRecorder.LastValue}");
			}
			if (shadowCasterRecorder.Valid)
			{
				stringBuilder.AppendLine($"Shadow Casters: {shadowCasterRecorder.LastValue}");
			}
			statsText = stringBuilder.ToString();
		}
	}

	private void OnGUI()
	{
		if (showRenderStat)
		{
			GUI.TextArea(new Rect(10f, 30f, 150f, 100f), statsText);
		}
	}
}
