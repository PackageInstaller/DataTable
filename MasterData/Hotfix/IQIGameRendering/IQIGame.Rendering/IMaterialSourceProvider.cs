namespace IQIGame.Rendering;

public interface IMaterialSourceProvider
{
	int GetSourceMaterialId(int materialId);

	void RecordMaterialSource(int materialId, int sourceMaterialId);
}
