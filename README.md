# Dapr Job API Demo

A simple demonstration of Dapr Jobs API with .NET 8 and Dapr 1.15.3.

## Overview

This demo shows how to:
- Schedule jobs using Dapr Jobs API
- Handle scheduled job executions
- Delete scheduled jobs

## Prerequisites

- Kubernetes cluster with Dapr 1.15.3 installed
- .NET 8 SDK
- kubectl configured to access your cluster

## NuGet Packages

This demo requires the following packages:
- `Dapr.Client` v1.15.3 - Contains `DaprJobSchedule` and related types
- `Dapr.Jobs` v1.15.3 - Contains Jobs API extensions

**Note**: The Jobs API is in **Alpha stage** in Dapr 1.15.3. Some methods like `DeleteJobAsync` are marked as obsolete and may change in future versions.

## How It Works

The application has three main endpoints:

1. **GET /** - Health check endpoint
2. **POST /schedule-job** - Schedule a new job
3. **DELETE /delete-job/{jobName}** - Delete a scheduled job
4. **Job Handler** - Automatically handles job executions from Dapr scheduler

## Testing the Application

### 1. Deploy to Kubernetes

The application is configured to run in the `test-devops` namespace.

```bash
kubectl apply -f k8s/deployment.yaml
```

### 2. Check if the pod is running

```bash
kubectl get pods -n test-devops -l app=daprdotnetjobapidemo
```

### 3. Port forward to access the application

```bash
kubectl port-forward -n test-devops deployment/daprdotnetjobapidemo 5000:5000
```

### 4. Schedule a job

```bash
curl -X POST http://localhost:5000/schedule-job
```

This will schedule a job called `my-simple-job` that:
- Starts after 10 seconds
- Runs every 2 minutes
- Repeats 5 times

### 5. View the logs

Watch the job executions in real-time:

```bash
kubectl logs -n test-devops -l app=daprdotnetjobapidemo -c daprdotnetjobapidemo -f
```

You should see logs like:
```
========================================
Job 'my-simple-job' started at 2025-10-16 09:30:00
Executing my-simple-job...
My-simple-job completed successfully!
Job 'my-simple-job' finished at 2025-10-16 09:30:03
========================================
```

### 6. Delete the job

```bash
curl -X DELETE http://localhost:5000/delete-job/my-simple-job
```

## Configuration

The application uses:
- **App Port**: 5000
- **Dapr App ID**: daprdotnetjobapidemo
- **Dapr Version**: 1.15.3
- **Namespace**: test-devops

## Notes

- The job schedule uses cron-like syntax: `@every 2m` means every 2 minutes
- The Dapr scheduler must be enabled in your Dapr installation
- Jobs are persisted by the Dapr scheduler, so they survive pod restarts
- The `Repeats` parameter limits how many times the job runs (set to 0 for infinite)

## Troubleshooting

**Problem**: Job not executing
- Check if Dapr scheduler is running: `kubectl get pods -n test-dapr -l app=dapr-scheduler-server`
- Check the dapr-sidecar logs: `kubectl logs -n test-devops -l app=daprdotnetjobapidemo -c daprsidecar`

**Problem**: Cannot schedule job
- Verify the Dapr sidecar is connected to the scheduler
- Check for errors in application logs

