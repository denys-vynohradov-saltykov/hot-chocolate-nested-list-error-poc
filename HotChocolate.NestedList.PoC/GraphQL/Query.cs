namespace HotChocolate.NestedList.PoC.GraphQL;

[QueryType]
public class Query
{
    [GraphQLName("coordinates")]
    [GraphQLType<NonNullType<ListType<NonNullType<ListType<NonNullType<ListType<FloatType>>>>>>>]
    public double[][][] GetCoordinates()
    {
        return
        [
            [
                [
                    10d,
                    20d
                ]
            ]
        ];
    }
}