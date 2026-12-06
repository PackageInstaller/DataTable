using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class ClickToMove : MonoBehaviour
{
	private NavMeshAgent LNMFJGLMKFL;

	private RaycastHit CGPPPMDDMIF;

	private Queue<Vector3> DKLBJDDIGPE = new Queue<Vector3>();

	private static ClickToMove BJNGHCLFJAL;

	private NavMeshPath AMCJABJINDL = new NavMeshPath();

	private void HDAACMBONMK()
	{
		BJNGHCLFJAL.DKLBJDDIGPE.Clear();
		BJNGHCLFJAL.LNMFJGLMKFL.ResetPath();
	}

	private void Start()
	{
		LNMFJGLMKFL = GetComponent<NavMeshAgent>();
	}

	private void OnEnable()
	{
		if (LNMFJGLMKFL != null)
		{
			if (NavMesh.SamplePosition(transform.position, out var hit, 1f, -1))
			{
				transform.position = hit.position;
			}
			LNMFJGLMKFL.enabled = true;
			LNMFJGLMKFL.ResetPath();
		}
		DKLBJDDIGPE.Clear();
	}

	private void Update()
	{
		if (BJNGHCLFJAL != this)
		{
			return;
		}
		if (Input.GetMouseButtonDown(0) && !Input.GetKey(KeyCode.LeftShift))
		{
			Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
			if (Physics.Raycast(ray.origin, ray.direction, out CGPPPMDDMIF))
			{
				if (BJNGHCLFJAL.DKLBJDDIGPE.Count == 0 && BJNGHCLFJAL.LNMFJGLMKFL.remainingDistance <= BJNGHCLFJAL.LNMFJGLMKFL.stoppingDistance)
				{
					BJNGHCLFJAL.LNMFJGLMKFL.SetDestination(CGPPPMDDMIF.point);
					Animator component = BJNGHCLFJAL.LNMFJGLMKFL.GetComponent<Animator>();
					component.SetBool("DzRunSwitch", value: true);
					component.SetFloat("MoveSpeed", 3f);
				}
				else if (BJNGHCLFJAL.DKLBJDDIGPE.Count < 10)
				{
					BJNGHCLFJAL.DKLBJDDIGPE.Enqueue(CGPPPMDDMIF.point);
				}
				for (int i = 0; i < 100; i++)
				{
					NavMesh.CalculatePath(LNMFJGLMKFL.transform.position + i * Vector3.forward, CGPPPMDDMIF.point + i * Vector3.forward, -1, AMCJABJINDL);
					NavMesh.FindClosestEdge(CGPPPMDDMIF.point + i * Vector3.forward, out var _, -1);
				}
			}
		}
		if (BJNGHCLFJAL.LNMFJGLMKFL.isOnNavMesh && BJNGHCLFJAL.LNMFJGLMKFL.remainingDistance <= BJNGHCLFJAL.LNMFJGLMKFL.stoppingDistance)
		{
			if (BJNGHCLFJAL.DKLBJDDIGPE.Count != 0)
			{
				Vector3 destination = BJNGHCLFJAL.DKLBJDDIGPE.Dequeue();
				BJNGHCLFJAL.LNMFJGLMKFL.SetDestination(destination);
			}
			else
			{
				BJNGHCLFJAL.LNMFJGLMKFL.GetComponent<Animator>().SetBool("DzRunSwitch", value: false);
			}
		}
	}

	private void GNHCKEGOAHC()
	{
		BJNGHCLFJAL = this;
	}
}
