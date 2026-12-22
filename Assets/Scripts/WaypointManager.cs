using UnityEngine;
using System.Collections.Generic;


/// <summary>
/// https://www.youtube.com/watch?v=rkuKu8xaVUk
/// </summary>
public class WaypointManager : MonoBehaviour
{

    public List<Transform> wayPoints = new List<Transform>();
    public bool isMoving;
    public int waypointIndex;
    public float moveSpeed;
    public float rotationSpeed;
    public bool isLoop;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartMoving();
    }

    public void StartMoving()
    {
        waypointIndex = 0;
        isMoving = true;
    }

    // Update is called once per frame
    // Pathing logic/
    void Update()
    {
        if (!isMoving)
        {
            return;
        }

        // Character follows all waypoints put down.
        if (waypointIndex < wayPoints.Count)
        {
        
        transform.position = Vector3.MoveTowards(
            current:transform.position, 
            target:wayPoints[waypointIndex].position, 
            Time.deltaTime*moveSpeed
            );

        // Turns in direction of the next waypoint
        var direction = transform.position - wayPoints[waypointIndex].position;
        var targetRotation = Quaternion.LookRotation(forward:direction, upwards:Vector3.up);
        transform.rotation=Quaternion.Lerp(a:transform.rotation, b:targetRotation, Time.deltaTime*rotationSpeed);


        // When we reach a waypoint, go to the next.
        var distance = Vector3.Distance(
            a:transform.position, 
            b:wayPoints[waypointIndex].position);

            if (distance <= 0.05f)
            {
                waypointIndex++;

                // If we want looping, if not, comment out.
                if (isLoop && waypointIndex >= wayPoints.Count)
                {
                    waypointIndex = 0;
                }
            }
        }

    }
}
