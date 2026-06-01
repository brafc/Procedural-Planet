using UnityEngine;
using Unity.Entities;
using Unity.Mathematics;

public class CreatureAuthoring : MonoBehaviour
{
	public float3 position;
	public float3 velocity;
	public float energy;
	public Genome genome;
	public float age;
	// neural network weights and creature state to be added

	private class Baker : Baker<CreatureAuthoring>
	{
		public override void Bake(CreatureAuthoring authoring)
		{
			Entity entity = GetEntity(TransformUsageFlags.Dynamic);

			AddComponent(entity, new CreatureData
			{
				position = authoring.position,
				velocity = authoring.velocity,
				energy = authoring.energy,
				genome = authoring.genome,
				age = authoring.age
			});
		}
	}
}